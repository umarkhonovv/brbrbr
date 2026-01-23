namespace Darian.Service.Application.DTOs.InventoryTransfers;

public class InventoryTransferLineCreateDto
{
    public decimal Quantity { get; set; }

    public int? FromWarehouseId { get; set; } = 1;
    public int? FromBinLocationId { get; set; }
    public int? FromBinLocationCellId { get; set; }

    public int? ToWarehouseId { get; set; } = 1;
    public int? ToBinLocationId { get; set; }
    public int? ToBinLocationCellId { get; set; }

    public int ItemId { get; set; }
}