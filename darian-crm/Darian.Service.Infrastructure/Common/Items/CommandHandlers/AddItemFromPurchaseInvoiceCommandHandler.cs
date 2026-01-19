using Darian.Service.Application.Common.Items.Events;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Infrastructure.Common.Items.CommandHandlers;

public class AddItemFromPurchaseInvoiceCommandHandler(IItemWarehousesService itemWarehousesService)
    : ICommandHandler<AddItemFromPurchaseInvoiceCommand, bool>
{
    public async Task<bool> Handle(AddItemFromPurchaseInvoiceCommand request, CancellationToken cancellationToken)
    {
        var itemWarehouses = request.PurchaseDocument.DocumentLines.Select(line => new ItemWarehouse
        {
            ItemId = line.ItemId,
            WarehouseId = line.WarehouseId,
            BinLocationId = line.BinLocationId,
            BinLocationCellId = line.BinLocationCellId,
            OnHand = line.Quantity, MinimumStock = 0
        });

        var result = await itemWarehousesService.AddOrUpdateItemWarehouseFromPurchaseInvoiceAsync(itemWarehouses, cancellationToken);

        if (!result)
            throw new InvalidOperationException("Failed to add or update item warehouses from purchase invoice.");

        return result;
    }
}