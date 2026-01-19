using AutoMapper;
using Darian.Service.Application.Common.InventoryTransfers.Commands;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Infrastructure.Helpers;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.InventoryTransfers.CommandHandlers;

public class CreateInventoryTransferCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper,
    IPushNotificationService notificationService
    ) : ICommandHandler<CreateInventoryTransferCommand, InventoryTransferGetDto>
{
    public async Task<InventoryTransferGetDto> Handle(CreateInventoryTransferCommand request, CancellationToken cancellationToken)
    {
        var inventoryTransfer = mapper.Map<InventoryTransfer>(request.InventoryTransferCreateDto);

        var workerId = HttpContextHelper.WorkerId;

        inventoryTransfer.FromWarehouseId = request.InventoryTransferCreateDto.FromWarehouseId ?? 1;
        inventoryTransfer.StatusId = request.InventoryTransferCreateDto.StatusId ?? 1;
        inventoryTransfer.WorkerId = workerId == -1 ? null : workerId;

        foreach (var item in inventoryTransfer.Lines)
        {
            item.FromWarehouseId = inventoryTransfer.FromWarehouseId;
            item.ToWarehouseId = inventoryTransfer.ToWarehouseId;
        }

        await EnsureInventoryTransferAsync(inventoryTransfer);
        //await EnsureAvailableQuantityAsync(inventoryTransfer, cancellationToken);

        await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await dbContext.AddAsync(inventoryTransfer, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        await notificationService.InventoryNotificationAsync(inventoryTransfer, cancellationToken);

        return mapper.Map<InventoryTransferGetDto>(inventoryTransfer);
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
        inventoryTransfer.ToWarehouse= await dbContext.Warehouses
            .FirstOrDefaultAsync(entity => entity.Id == inventoryTransfer.ToWarehouseId)
            ?? throw new InvalidOperationException($"Warehouse does not exist with ID {inventoryTransfer.ToWarehouseId}");
        //if (!await dbContext.Warehouses.AnyAsync(entity => entity.Id == inventoryTransfer.ToWarehouseId))
        //    throw new InvalidOperationException($"Warehouse does not exist with ID {inventoryTransfer.ToWarehouseId}");

        if (inventoryTransfer.WorkerId is not null)
            inventoryTransfer.Worker = await dbContext.Workers
                .FirstOrDefaultAsync(entity => entity.Id == inventoryTransfer.WorkerId)
                ?? throw new InvalidOperationException($"Warehouse does not exist with ID {inventoryTransfer.WorkerId}");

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

    private async Task EnsureAvailableQuantityAsync(InventoryTransfer inventoryTransfer, CancellationToken cancellationToken)
    {
        foreach (var line in inventoryTransfer.Lines)
        {
            var availableQuantity = await dbContext.ItemWarehouses
                .Where(entity => entity.ItemId == line.ItemId && entity.WarehouseId == inventoryTransfer.FromWarehouseId
                && (inventoryTransfer.FromBinLocationId == null || entity.BinLocationId == inventoryTransfer.FromBinLocationId)
                && (inventoryTransfer.FromBinLocationCellId == null || entity.BinLocationCellId == inventoryTransfer.FromBinLocationCellId))
                .SumAsync(entity => entity.OnHand, cancellationToken);

            if (availableQuantity < line.Quantity)
                throw new InvalidOperationException($"Not enough quantity for item ID {line.ItemId} in warehouse ID {inventoryTransfer.FromWarehouseId}");
        }
    }
}