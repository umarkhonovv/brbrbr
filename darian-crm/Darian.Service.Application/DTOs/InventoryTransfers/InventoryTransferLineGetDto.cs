namespace Darian.Service.Application.DTOs.InventoryTransfers;

public class InventoryTransferLineGetDto
{
    public int Id { get; set; }

    public decimal Quantity { get; set; }

    public int FromWarehouseId { get; set; }
    public string FromWarehouseName { get; set; } = null!;
    public int? FromBinLocationId { get; set; }
    public string? FromBinLocationName { get; set; }
    public int? FromBinLocationCellId { get; set; }
    public string? FromBinLocationCellName { get; set; }

    public int ToWarehouseId { get; set; }
    public string ToWarehouseName { get; set; } = null!;
    public int? ToBinLocationId { get; set; }
    public string? ToBinLocationName { get; set; }
    public int? ToBinLocationCellId { get; set; }
    public string? ToBinLocationCellName { get; set; }

    public int ItemId { get; set; }
    public string Model { get; set; } = null!;
    public string ItemCode { get; set; } = null!;
    public int ItemBrandId { get; set; }
    public string? ItemBrand { get; set; }
    public int? ItemGroupId { get; set; }
    public string? ItemGroup { get; set; }
    public string? TypeOfGood { get; set; }

    public int InventoryTransferId { get; set; }
}