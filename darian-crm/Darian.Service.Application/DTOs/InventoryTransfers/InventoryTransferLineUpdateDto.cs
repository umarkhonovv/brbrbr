namespace Darian.Service.Application.DTOs.InventoryTransfers;

public class InventoryTransferLineUpdateDto
{
    public int Id { get; set; }

    public decimal Quantity { get; set; }

    public int FromWarehouseId { get; set; }
    public int? FromBinLocationId { get; set; }
    public int? FromBinLocationCellId { get; set; }

    public int ToWarehouseId { get; set; }
    public int? ToBinLocationId { get; set; }
    public int? ToBinLocationCellId { get; set; }

    public int ItemId { get; set; }
}