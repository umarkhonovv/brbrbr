namespace Darian.Service.Application.DTOs.InventoryTransfers;

public class InventoryTransferGetDto
{
    public int Id { get; set; }

    public DateOnly DocDate { get; set; }

    public int FromWarehouseId { get; set; }
    public string FromWarehouseName { get; set; } = default!;
    public int? FromBinLocationId { get; set; }
    public string? FromBinLocationName { get; set; }
    public int? FromBinLocationCellId { get; set; }
    public string? FromBinLocationCellName { get; set; }

    public int ToWarehouseId { get; set; }
    public string ToWarehouseName { get; set; } = default!;
    public int? ToBinLocationId { get; set; }
    public string? ToBinLocationName { get; set; }
    public int? ToBinLocationCellId { get; set; }
    public string? ToBinLocationCellName { get; set; }

    public int StatusId { get; set; }
    public string? Status { get; set; }

    public string StatusNameUz { get; set; } = default!;

    public string StatusNameRu { get; set; } = default!;

    public string? Description { get; set; }

    public int? WorkerId { get; set; }

    public string? WorkerName { get; set; }

    public int? ReceiverId { get; set; }
    public string? ReceiverName { get; set; } 

    public string? Warranty { get; set; }

    public int? RequestId { get; set; }

    public ICollection<InventoryTransferLineGetDto> Lines { get; set; } = [];

    public ICollection<InventoryTransferAssetGetDto> Assets { get; set; } = [];
}