namespace Darian.Service.Application.DTOs.InventoryTransfers;

public class InventoryTransferUpdateDto
{
    public int Id { get; set; }

    public DateOnly DocDate { get; set; } = default!;

    public int FromWarehouseId { get; set; }
    public int? FromBinLocationId { get; set; }
    public int? FromBinLocationCellId { get; set; }

    public int ToWarehouseId { get; set; }
    public int? ToBinLocationId { get; set; }
    public int? ToBinLocationCellId { get; set; }

    public int StatusId { get; set; }

    public int? ReceiverId { get; set; }
    public int? RequestId { get; set; }

    public string? Warranty { get; set; }

    public ICollection<InventoryTransferLineUpdateDto> Lines { get; set; } = [];

    public ICollection<InventoryTransferAssetUpdateDto> Assets { get; set; } = [];
}