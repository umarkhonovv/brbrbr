using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Domain.Entities.InventoryTransfers;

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

    public int? ReceiverId { get; set; }

    public int? RequestId { get; set; }
    public string? Warranty { get; set; }

    public ICollection<InventoryTransferLineCreateDto> Lines { get; set; } = [];

    public ICollection<InventoryTransferAssetCreateDto> Assets { get; set; } = [];
}