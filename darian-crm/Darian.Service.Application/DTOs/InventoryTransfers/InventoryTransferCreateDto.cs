namespace Darian.Service.Application.DTOs.InventoryTransfers;

public class InventoryTransferCreateDto
{
    public DateOnly DocDate { get; set; } = default!;

    public int? FromWarehouseId { get; set; }
    public int? FromBinLocationId { get; set; } 
    public int? FromBinLocationCellId { get; set; }

    public int? ToWarehouseId { get; set; }
    public int? ToBinLocationId { get; set; }
    public int? ToBinLocationCellId { get; set; }

    public int? StatusId { get; set; }

    public string? Description { get; set; }
    
    public ICollection<InventoryTransferLineCreateDto> Lines { get; set; } = [];
}