using AutoMapper;
using Darian.Service.Application.Common.CashTransactions.Services;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

public class CreateRequestCommandHandler(
    IRequestsService requests,
    IWorkersService workersService,
    IBranchesService branchesService,
    IRequestTypesService requestTypesService,
    IRequestStatusesService requestStatusesService,
    IServicesService servicesService,
    IClientsService clientsService,
    IMapper mapper,
    IPushNotificationService notificationService,
    ICashTransactionService cashTransactionService,
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateRequestCommand, (ClientRequest request, RequestWarningGetDto? waring)>
{
    public async Task<(ClientRequest request, RequestWarningGetDto? waring)> Handle(CreateRequestCommand request, CancellationToken cancellationToken)
    {
        var requestCreateDto = request.RequestCreateDto;
        var closedIds = new List<int> { 6, 7, 8, 9 };
        RequestWarningGetDto? warning = null;

        var client = await clientsService.GetByIdAsync(requestCreateDto.ClientId, cancellationToken);
        if (client is null)
            throw new ArgumentException($"Client with ID {requestCreateDto.ClientId} does not exist.");

        var serviceEntity = await servicesService.GetByIdAsync(requestCreateDto.ServiceId, cancellationToken);
        if (serviceEntity is null)
            throw new ArgumentException($"Service with ID {requestCreateDto.ServiceId} does not exist.");

        var worker = await workersService
            .Get(entity => entity.Id == requestCreateDto.WorkerId)
            .Include(entity => entity.CashAccount)
            .FirstOrDefaultAsync(cancellationToken);
        if (worker is null)
            throw new ArgumentException($"Worker with ID {requestCreateDto.WorkerId} does not exist.");

        var branch = await branchesService.GetByIdAsync(requestCreateDto.BranchId, cancellationToken);
        if (branch is null)
            throw new ArgumentException($"Branch with ID {requestCreateDto.BranchId} does not exist.");

        var requestType = await requestTypesService.GetByIdAsync(requestCreateDto.RequestTypeId, cancellationToken);
        if (requestType is null)
            throw new ArgumentException($"Request Type with ID {requestCreateDto.RequestTypeId} does not exist.");

        var requestStatus = await requestStatusesService.GetByIdAsync(requestCreateDto.RequestStatusId, cancellationToken);
        if (requestStatus is null)
            throw new ArgumentException($"Request Status with ID {requestCreateDto.RequestStatusId} does not exist.");

        if (worker.CashAccount is null && (request.RequestCreateDto.RequestStatusId == 5 || request.RequestCreateDto.RequestStatusId == 6))
            warning = new RequestWarningGetDto();

        var clientRequest = mapper.Map<ClientRequest>(requestCreateDto);
        clientRequest.CreatedByWho = requestCreateDto.CreatedByUser;
        clientRequest.CreatedTime = DateTime.UtcNow.AddHours(5);

        if (closedIds.Contains(clientRequest.RequestStatusId))
            clientRequest.CloseTime = DateTimeOffset.UtcNow;

        var createdEntity = await requests.CreateAsync(clientRequest, cancellationToken);

        if (createdEntity is null)
            throw new InvalidOperationException("Failed to create request.");

        if (worker.CashAccount is not null && (request.RequestCreateDto.RequestStatusId == 5 || request.RequestCreateDto.RequestStatusId == 6))
        {
            var transactionLine = new CashAccountTransactionCreateDto()
            {
                Amount = serviceEntity.Price is not null ? serviceEntity.Price.Value : 0,
                CashAccountId = worker.CashAccount.Id,
                SourceType = ESourceType.Request,
                SourceTypeId = clientRequest.Id,
                TransactionType = ETransactionType.InFlow,
                UserId = worker.UserId,
            };

            await cashTransactionService.AddLineAsync(transactionLine, saveChanges: true, cancellationToken: cancellationToken);
        }

        if (requestCreateDto.InventoryTransferIds != null && requestCreateDto.InventoryTransferIds.Any())
        {
            var transfers = await dbContext.InventoryTransfers
                .Where(t => requestCreateDto.InventoryTransferIds.Contains(t.Id))
                .ToListAsync(cancellationToken);

            foreach (var transfer in transfers)
            {
                transfer.ClientRequestId = createdEntity.Id;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await notificationService.RequestNotificationAsync(createdEntity, cancellationToken);

        return (createdEntity, warning);
    }
}