using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Domain.Entities.InventoryTransfers;

public class InventoryTransferLine : AuditableEntity
{
    public decimal Quantity { get; set; }

    public int FromWarehouseId { get; set; }
    public Warehouse FromWarehouse { get; set; } = default!;
    public int? FromBinLocationId { get; set; }
    public BinLocation? FromBinLocation { get; set; }
    public int? FromBinLocationCellId { get; set; }
    public BinLocationCell? FromBinLocationCell { get; set; }

    public int ToWarehouseId { get; set; }
    public Warehouse ToWarehouse { get; set; } = default!;
    public int? ToBinLocationId { get; set; }
    public BinLocation? ToBinLocation { get; set; }
    public int? ToBinLocationCellId { get; set; }
    public BinLocationCell? ToBinLocationCell { get; set; }

    public int ItemId { get; set; }
    public Item Item { get; set; } = default!;

    public int InventoryTransferId { get; set; }
    public InventoryTransfer InventoryTransfer { get; set; } = default!;
}