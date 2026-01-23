using Darian.Service.Application.Common.CashTransactions.Services;
using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Domain.Enums;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

public class UpdateRequestCommandHandler(
    ApplicationDbContext applicationDbContext,
    IRequestStatusesService requestStatusesService,
    IWorkersService workersService,
    IUserContext userContext,
    ICashTransactionService cashTransactionService,
    ApplicationDbContext dbContext
) : ICommandHandler<UpdateRequestCommand, (bool, RequestWarningGetDto? warning)>
{
    public async Task<(bool, RequestWarningGetDto? warning)> Handle(UpdateRequestCommand request, CancellationToken cancellationToken)
    {
        var dto = request.RequestUpdateDto;
        RequestWarningGetDto? warning = null;
        var isTransaction = false;
        Worker worker = default;
        var closedIds = new List<int> { 6, 7, 8, 9 };

        // Fetch and validate related entities
        var clientRequest = await FetchEntitiesAsync(dto, cancellationToken);

        var log = new AuditLog
        {
            EntityId = dto.Id,
            EntityType = nameof(ClientRequest),
            ModifiedById = userContext.GetRequiredUserId(),
            ModifiedTime = DateTimeOffset.UtcNow,
            OldValueJson = await GetChangesAsync(dto.Id, cancellationToken),
        };

        var currentRequestStatusId = clientRequest.RequestStatusId;

        if ((currentRequestStatusId == 5 || currentRequestStatusId == 6) && clientRequest.WorkerId != dto.WorkerId)
            throw new ArgumentException($"When request status ID equal to 5 or 6, it is not possible to update worker." +
                $"Current worker ID: {clientRequest.WorkerId}. Changing worker ID: {dto.WorkerId}.");

        if (!closedIds.Contains(clientRequest.RequestStatusId) && closedIds.Contains(dto.RequestStatusId))
            clientRequest.CloseTime = DateTimeOffset.UtcNow;

        //if (closedIds.Contains(dto.RequestStatusId) && clientRequest.ItemId != dto.ItemId)
        //    throw new InvalidOperationException($"It is not allowed to change item to closed request.");

        // Update request fields
        clientRequest.ModifiedTime = DateTime.UtcNow.AddHours(5);
        clientRequest.RequestStatusId = dto.RequestStatusId;
        clientRequest.RequestTypeId = dto.RequestTypeId;
        clientRequest.WorkerId = dto.WorkerId;
        clientRequest.IsUrgent = dto.IsUrgent;
        clientRequest.SerialNumber = dto.SerialNumber;
        clientRequest.WorkerComment = dto.WorkerComment;
        clientRequest.ItemId = dto.ItemId;
        clientRequest.ServiceId = dto.ServiceId;
        clientRequest.ServiceEntity = await applicationDbContext.Services.FirstOrDefaultAsync(entity => entity.Id == dto.ServiceId, cancellationToken: cancellationToken)
            ?? throw new ArgumentException($"Service does not exist with ID '{dto.ServiceId}'");
        if (clientRequest.ServiceEntity.ServiceTypeId != dto.ServiceTypeId || clientRequest.ServiceEntity.ServiceGroupId != dto.ServiceGroupId)
        {
            var serviceType = await applicationDbContext.ServiceTypes.FirstOrDefaultAsync(entity => entity.Id == request.RequestUpdateDto.ServiceTypeId, cancellationToken: cancellationToken)
                ?? throw new InvalidOperationException($"Service type is not found with ID '{request.RequestUpdateDto.ServiceTypeId}.'");
            clientRequest.ServiceEntity.ServiceType = serviceType;
            clientRequest.ServiceEntity.ServiceGroupId = dto.ServiceGroupId;
        }

        if (currentRequestStatusId != 5 && currentRequestStatusId != 6 && (dto.RequestStatusId == 5 || dto.RequestStatusId == 6))
        {
            worker = await applicationDbContext.Workers
                .Include(entity => entity.CashAccount)
                .FirstOrDefaultAsync(entity => entity.Id == clientRequest.WorkerId, cancellationToken)
                ?? throw new ArgumentException($"Worker does not exist with ID '{clientRequest.WorkerId}'");
            if (worker.CashAccount == null)
                warning = new();
            else
            {
                isTransaction = true;
                //worker.CashAccount.Balance += clientRequest.ServiceEntity.Price is not null ? clientRequest.ServiceEntity.Price.Value : 0;
            }
        }

        UpdateAssets(clientRequest, dto.Assets);

        // Inventory Transfers logikasini chaqiramiz
        await UpdateInventoryTransfersAsync(clientRequest, dto.InventoryTransferIds, cancellationToken);

        // Save all changes to the database
        await applicationDbContext.SaveChangesAsync(cancellationToken);

        log.NewValueJson = await GetChangesAsync(dto.Id, cancellationToken);
        await applicationDbContext.AddAsync(log, cancellationToken);
        await applicationDbContext.SaveChangesAsync(cancellationToken);

        if (isTransaction && worker is not null)
        {
            var transactionLine = new CashAccountTransactionCreateDto()
            {
                Amount = clientRequest.ServiceEntity.Price is not null ? clientRequest.ServiceEntity.Price.Value : 0,
                CashAccountId = worker!.CashAccount!.Id,
                SourceType = ESourceType.Request,
                SourceTypeId = clientRequest.Id,
                TransactionType = ETransactionType.InFlow,
                UserId = worker.UserId,
            };

            await cashTransactionService.AddLineAsync(transactionLine, saveChanges: true, cancellationToken: cancellationToken);
        }

        return (true, warning);
    }

    private async Task<ClientRequest> FetchEntitiesAsync(
        RequestUpdateDto dto, CancellationToken cancellationToken)
    {
        // Include Assets in the query to load them
        var clientRequest = await applicationDbContext.ClientRequests
                                .Include(x => x.Assets)
                                .Include(entity => entity.ServiceEntity)
                                .Where(x => x.Id == dto.Id)
                                .SingleOrDefaultAsync(cancellationToken)
                            ?? throw new ArgumentException($"Request with ID {dto.Id} does not exist.");

        _ = await requestStatusesService.GetByIdAsync(dto.RequestStatusId, cancellationToken)
            ?? throw new ArgumentException($"Request Status with ID {dto.RequestStatusId} does not exist.");

        _ = await workersService.GetByIdAsync(dto.WorkerId, cancellationToken)
            ?? throw new ArgumentException($"Worker with ID {dto.WorkerId} does not exist.");

        /*
        _ = await applicationDbContext.Items
                .FirstOrDefaultAsync(i => i.Id == dto.ItemId, cancellationToken)
            ?? throw new ArgumentException($"Item with ID {dto.ItemId} does not exist.");
            */
        
        _ = await applicationDbContext
                .Set<ServiceEntity>()
                .FirstOrDefaultAsync(entity => entity.Id == dto.ServiceId, cancellationToken: cancellationToken)
            ?? throw new ArgumentException($"Service with ID {dto.ServiceId} does not exist.");

        return clientRequest;
    }

    private void UpdateAssets(ClientRequest request, List<RequestAssetKeysUpdateDto> updatedAssets)
    {
        // Get the IDs that should exist after update (existing assets have ID > 0)
        var incomingAssetIds = updatedAssets.Where(a => a.Id > 0).Select(a => a.Id).ToHashSet();
        var newAssets = updatedAssets.Where(a => a.Id == 0).ToList();

        // Remove assets that are not in the incoming list
        var assetsToRemove = request.Assets.Where(a => !incomingAssetIds.Contains(a.Id)).ToList();
        foreach (var asset in assetsToRemove) request.Assets.Remove(asset);

        // Update existing assets or add new ones if they don't exist
        foreach (var dto in updatedAssets.Where(a => a.Id > 0))
        {
            var existingAsset = request.Assets.FirstOrDefault(a => a.Id == dto.Id);
            if (existingAsset != null)
                // Update the existing tracked entity
                existingAsset.Key = dto.Key;
            else
                // Asset with this ID doesn't exist, add it as new
                request.Assets.Add(new RequestAssetKeys
                {
                    Key = dto.Key,
                    ClientRequestId = request.Id
                });
        }

        // Add new assets (those with ID = 0)
        foreach (var dto in newAssets)
            request.Assets.Add(new RequestAssetKeys
            {
                Key = dto.Key,
                ClientRequestId = request.Id
            });
    }

    private async Task UpdateInventoryTransfersAsync(ClientRequest request, List<int>? incomingIds, CancellationToken cancellationToken)
    {
        // DTO null kelishi mumkin bo'lsa, bo'sh listga aylantiramiz
        incomingIds ??= new List<int>();

        // 1. Hozirgi ulangan transferlar (clientRequest.InventoryTransfers orqali keladi)
        var currentTransfers = request.InventoryTransfers.ToList();

        // 2. DISCONNECT: Eskilarini uzib yuboramiz
        // Agar transfer hozir ulangan bo'lsa-yu, lekin DTO ichida kelmagan bo'lsa
        foreach (var transfer in currentTransfers)
        {
            if (!incomingIds.Contains(transfer.Id))
            {
                transfer.ClientRequestId = null; // Bog'lanishni uzamiz (bazadan o'chmaydi)
            }
        }

        // 3. CONNECT: Yangilarini ulaymiz
        // DTO-da bor, lekin hozirgi ro'yxatda yo'q ID-larni aniqlaymiz
        var currentIds = currentTransfers.Select(t => t.Id).ToHashSet();
        var idsToAdd = incomingIds.Where(id => !currentIds.Contains(id)).ToList();

        if (idsToAdd.Any())
        {
            // Bazadan o'sha transferlarni topamiz
            var transfersToConnect = await applicationDbContext.InventoryTransfers
                .Where(t => idsToAdd.Contains(t.Id))
                .ToListAsync(cancellationToken);

            foreach (var transfer in transfersToConnect)
            {
                // Obyektni kolleksiyaga qo'shamiz, EF Core avtomatik FK-ni yangilaydi
                request.InventoryTransfers.Add(transfer);
            }
        }
    }

    async Task<string> GetChangesAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await applicationDbContext
            .Set<ClientRequest>()
            .AsNoTracking()
            .Select(r => new RequestGetDto
            {
                Id = r.Id,
                DocDate = r.DocDate.ToString("dd.MM.yyyy"),
                DueDate = r.DueDate.ToString("dd.MM.yyyy"),
                RequestTypeId = r.RequestTypeId,
                RequestType = r.RequestType.Name,
                RequestStatusId = r.RequestStatusId,
                RequestStatus = r.RequestStatus.Name,
                ClientId = r.ClientId,
                ClientName = r.Client.CardName,
                ClientPhoneNumber = r.Client.PhoneNumber,
                ClientPhoneNumber1 = r.Client.PhoneNumber1,
                ClientPhoneNumber2 = r.Client.PhoneNumber2,
                ClientPhoneNumber3 = r.Client.PhoneNumber3,
                ClientAddress = r.Client.Address,
                Phone1 = r.Phone1,
                ServiceId = r.ServiceId,
                ServiceName = r.ServiceEntity.Name,
                ServiceType = r.ServiceEntity.ServiceType.Name,
                Description = r.Description,
                BranchName = r.Branch.Name,
                BranchId = r.BranchId,
                WorkerId = r.WorkerId,
                WorkerName = r.Worker.Name,
                IsDelivery = r.IsDelivery,
                Assets = r.Assets,
                IsUrgent = r.IsUrgent,
                ItemName = r.Item.ItemModel != null ? r.Item.ItemModel.Name : null,
                Brand = r.Item.Brand != null ? r.Item.Brand.Name : null,
                Model = r.Item.ItemModel != null ? r.Item.ItemModel.Name : null,
                SerialNumber = r.SerialNumber,
                WorkerComment = r.WorkerComment,
                SaleDate = r.SaleDate.ToString("dd.MM.yyyy"),
                CreatedByUser = r.CreatedByWho
            }).FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

        var option = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true,
        };
        var value = JsonSerializer.Serialize(entity, option);

        return value;
    }
}