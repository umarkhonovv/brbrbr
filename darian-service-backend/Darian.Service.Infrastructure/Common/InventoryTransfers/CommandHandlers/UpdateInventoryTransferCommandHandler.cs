using AutoMapper;
using Darian.Service.Application.Common.InventoryTransfers.Commands;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.InventoryTransfers.CommandHandlers;

public class UpdateInventoryTransferCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper,
    IUserContext userContext
    ) : ICommandHandler<UpdateInventoryTransferCommand, InventoryTransferGetDto>
{
    public async Task<InventoryTransferGetDto> Handle(UpdateInventoryTransferCommand request, CancellationToken cancellationToken)
    {
        var transfer = mapper.Map<InventoryTransfer>(request.UpdateDto);
        foreach (var item in transfer.Lines)
        {
            item.ToWarehouseId = transfer.ToWarehouseId;
            item.FromWarehouseId = transfer.FromWarehouseId;
        }
        var existTransfer = await dbContext.InventoryTransfers
            .Include(entity => entity.Status)
            .Include(entity => entity.Assets)
            .FirstOrDefaultAsync(entity => entity.Id == transfer.Id, cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException($"An inventory transfer is not exists with ID {transfer.Id}");

        if (existTransfer.StatusId == 5)
            throw new InvalidOperationException($"It is not possible to edit inventory transfer with STATUS '{existTransfer.Status.Name}'.");

        if (transfer.StatusId == 5)
            return await GetStatusFinishedAsync(existTransfer.Id, cancellationToken);

        await EnsureInventoryTransferAsync(transfer);
        await dbContext.Database.BeginTransactionAsync(cancellationToken);

        //var log = new AuditLog
        //{
        //    EntityId = existTransfer.Id,
        //    EntityType = nameof(InventoryTransfer),
        //    ModifiedTime = DateTimeOffset.UtcNow,
        //    ModifiedById = userContext.GetRequiredUserId(),
        //    OldValueJson = await GetChanges(transfer.Id, cancellationToken)
        //};

        existTransfer.DocDate = transfer.DocDate;
        if (existTransfer.FromWarehouseId != transfer.FromWarehouseId)
        {
            existTransfer.FromWarehouse = default;
            existTransfer.FromWarehouseId = transfer.FromWarehouseId;
        }
        if (existTransfer.ToWarehouseId != transfer.ToWarehouseId)
        {
            existTransfer.ToWarehouse = default;
            existTransfer.ToWarehouseId = transfer.ToWarehouseId;
        }
        if (existTransfer.FromBinLocationId != transfer.FromBinLocationId)
        {
            existTransfer.FromBinLocation = default;
            existTransfer.FromBinLocationId = transfer.FromBinLocationId;
        }
        if (existTransfer.ToBinLocationId != transfer.ToBinLocationId)
        {
            existTransfer.ToBinLocation = default;
            existTransfer.ToBinLocationId = transfer.ToBinLocationId;
        }
        if (existTransfer.FromBinLocationCellId != transfer.FromBinLocationCellId)
        {
            existTransfer.FromBinLocationCell = default;
            existTransfer.FromBinLocationCellId = transfer.FromBinLocationCellId;
        }
        if (existTransfer.ToBinLocationCellId != transfer.ToBinLocationCellId)
        {
            existTransfer.ToBinLocationCell = default;
            existTransfer.ToBinLocationCellId = transfer.ToBinLocationCellId;
        }

        // update transfer lines
        var updateLineIds = transfer.Lines.Select(entity => entity.Id).ToList();
        var toDeleteLines = await dbContext.InventoryTransferLines
            .Where(entity => entity.InventoryTransferId == existTransfer.Id && !updateLineIds.Contains(entity.Id))
            .ExecuteDeleteAsync(cancellationToken);

        existTransfer.StatusId = request.UpdateDto.StatusId;
        existTransfer.ReceiverId = request.UpdateDto.ReceiverId;
        existTransfer.Warranty = request.UpdateDto.Warranty;
        existTransfer.ClientRequestId = request.UpdateDto.RequestId;
        existTransfer.Lines = transfer.Lines;


        if (existTransfer.Assets != null)
        {
            foreach (var oldAsset in existTransfer.Assets)
            {
                oldAsset.InventoryTransferId = null;
            }
        }

        // Yangi kelgan assetlarni bog'laymiz
        if (request.UpdateDto.Assets != null && request.UpdateDto.Assets.Any())
        {
            var assetKeys = request.UpdateDto.Assets.Select(a => a.Key).ToList();

            var newAssets = await dbContext.Assets
                .Where(a => assetKeys.Contains(a.Key))
                .ToListAsync(cancellationToken);

            foreach (var asset in newAssets)
            {
                asset.InventoryTransferId = existTransfer.Id;
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        //log.NewValueJson = await GetChanges(transfer.Id);
        //await dbContext.Set<AuditLog>().AddAsync(log);
        //await dbContext.SaveChangesAsync();
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        return mapper.Map<InventoryTransferGetDto>(existTransfer);
    }


    private async Task EnsureInventoryTransferAsync(InventoryTransfer inventoryTransfer)
    {
        // FromWarehouse
        if (!await dbContext.Warehouses.AnyAsync(entity => entity.Id == inventoryTransfer.FromWarehouseId))
            throw new InvalidOperationException($"Warehouse does not exist with ID {inventoryTransfer.FromWarehouseId}");

        // FromBinLocation
        if (inventoryTransfer.FromBinLocationId is not null)
        {
            var fromBinLocationExists = await dbContext.BinLocations
                .AnyAsync(entity => entity.Id == inventoryTransfer.FromBinLocationId && entity.WarehouseId == inventoryTransfer.FromWarehouseId);

            if (!fromBinLocationExists)
                throw new InvalidOperationException($"Bin location does not exist with ID {inventoryTransfer.FromBinLocationId} in warehouse ID {inventoryTransfer.FromWarehouseId}");
        }

        // FromBinLocationCell
        if (inventoryTransfer.FromBinLocationId is not null && inventoryTransfer.FromBinLocationCellId is not null)
        {
            var fromCellExists = await dbContext.BinLocationCells
                .AnyAsync(entity => entity.Id == inventoryTransfer.FromBinLocationCellId && entity.BinLocationId == inventoryTransfer.FromBinLocationId);

            if (!fromCellExists)
                throw new InvalidOperationException($"Bin location cell does not exist with ID {inventoryTransfer.FromBinLocationCellId} in bin location ID {inventoryTransfer.FromBinLocationId}");
        }

        // ToWarehouse
        if (!await dbContext.Warehouses.AnyAsync(entity => entity.Id == inventoryTransfer.ToWarehouseId))
            throw new InvalidOperationException($"Warehouse does not exist with ID {inventoryTransfer.ToWarehouseId}");

        // ToBinLocation
        if (inventoryTransfer.ToBinLocationId is not null)
        {
            var toBinLocationExists = await dbContext.BinLocations
                .AnyAsync(entity => entity.Id == inventoryTransfer.ToBinLocationId && entity.WarehouseId == inventoryTransfer.ToWarehouseId);

            if (!toBinLocationExists)
                throw new InvalidOperationException($"Bin location does not exist with ID {inventoryTransfer.ToBinLocationId} in warehouse ID {inventoryTransfer.ToWarehouseId}");
        }

        // ToBinLocationCell
        if (inventoryTransfer.ToBinLocationId is not null && inventoryTransfer.ToBinLocationCellId is not null)
        {
            var toCellExists = await dbContext.BinLocationCells
                .AnyAsync(entity => entity.Id == inventoryTransfer.ToBinLocationCellId && entity.BinLocationId == inventoryTransfer.ToBinLocationId);

            if (!toCellExists)
                throw new InvalidOperationException($"Bin location cell does not exist with ID {inventoryTransfer.ToBinLocationCellId} in bin location ID {inventoryTransfer.ToBinLocationId}");
        }

        if (!await dbContext.InventoryTransferStatuses.AnyAsync(entity => entity.Id == inventoryTransfer.StatusId))
            throw new InvalidOperationException($"Inventory transfer status is not exists with ID {inventoryTransfer.StatusId}");
    }

    private async Task<string> GetChanges(int id, CancellationToken cancellationToken = default)
    {
        var transfer = await dbContext
            .Set<InventoryTransfer>()
            .AsNoTracking()
            .Where(entity => entity.Id == id)
            .Include(entity => entity.FromWarehouse)
            .Include(entity => entity.ToWarehouse)
            .Include(entity => entity.FromBinLocation)
            .Include(entity => entity.ToBinLocation)
            .Include(entity => entity.FromBinLocationCell)
            .Include(entity => entity.ToBinLocationCell)
            .Include(entity => entity.Worker)
            .Include(entity => entity.Status)
            .Include(entity => entity.Lines)
            .FirstOrDefaultAsync(cancellationToken);

        var transferDto = mapper.Map<InventoryTransfer>(transfer);

        var option = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true
        };
        var value = JsonSerializer.Serialize(transferDto, option);

        return value;
    }

    private async Task<InventoryTransferGetDto> GetStatusFinishedAsync(int id, CancellationToken cancellationToken = default)
    {
        var existsTransfer = await dbContext.InventoryTransfers
            .Include(entity => entity.Lines)
            .FirstOrDefaultAsync(entity => entity.Id == id)
            ?? throw new ArgumentNullException();

        existsTransfer.StatusId = 5;

        foreach (var exist in existsTransfer.Lines)
        {
            var fromItemWarehouse = await dbContext.ItemWarehouses
                .FirstOrDefaultAsync(entity => entity.WarehouseId == exist.FromWarehouseId && entity.ItemId == exist.ItemId
                    && entity.BinLocationId == exist.FromBinLocationId && entity.BinLocationCellId == exist.FromBinLocationCellId);

            if (fromItemWarehouse is null || fromItemWarehouse.OnHand < exist.Quantity)
                throw new InvalidOperationException($"There is not enough item with ID '{exist.ItemId}' in warehouse with ID '{exist.FromWarehouseId}'");

            fromItemWarehouse.OnHand -= exist.Quantity;

            var toItemWarehouse = await dbContext.ItemWarehouses
                .FirstOrDefaultAsync(entity => entity.WarehouseId == exist.ToWarehouseId && entity.ItemId == exist.ItemId
                    && entity.BinLocationId == exist.ToBinLocationId && entity.BinLocationCellId == exist.ToBinLocationCellId);

            if (toItemWarehouse is null)
                await dbContext.ItemWarehouses.AddAsync(new ItemWarehouse
                {
                    WarehouseId = exist.ToWarehouseId,
                    BinLocationId = exist.FromBinLocationId,
                    BinLocationCellId = exist.ToBinLocationCellId,
                    ItemId = exist.ItemId,
                    OnHand = exist.Quantity,
                });
            else
                toItemWarehouse.OnHand += exist.Quantity;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<InventoryTransferGetDto>(existsTransfer);
    }
}