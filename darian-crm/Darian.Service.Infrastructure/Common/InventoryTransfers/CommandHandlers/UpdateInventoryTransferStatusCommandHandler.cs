using AutoMapper;
using Darian.Service.Application.Common.InventoryTransfers.Commands;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.InventoryTransfers.CommandHandlers;

public class UpdateInventoryTransferStatusCommandHandler(ApplicationDbContext dbContext, IMapper mapper)
    : ICommandHandler<UpdateInventoryTransferStatusCommand, InventoryTransferGetDto>
{
    public async Task<InventoryTransferGetDto> Handle(UpdateInventoryTransferStatusCommand request, CancellationToken cancellationToken)
    {
        var existsTransfer = await dbContext.InventoryTransfers
            .Include(entity => entity.Lines)
            .FirstOrDefaultAsync(entity => entity.Id == request.UpdateDto.InventoryTransferId)
            ?? throw new ArgumentNullException();

        if (existsTransfer.StatusId == 5)
            throw new InvalidOperationException($"It is not possible to edit inventory transfer with STATUS '{existsTransfer.Status.Name}'.");

        if (request.UpdateDto.InventoryTransferStatusId != 5)
        {
            existsTransfer.StatusId = request.UpdateDto.InventoryTransferStatusId;
            await dbContext.SaveChangesAsync(cancellationToken);

            return mapper.Map<InventoryTransferGetDto>(existsTransfer);
        }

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