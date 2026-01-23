using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Item;

public class ItemWarehouseGetDto
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public string? ItemName { get; set; }

    public string ItemCode { get; set; } = null!;

    public int? ItemGroupId { get; set; }

    public string? ItemGroup { get; set; } = null!;

    public int? ItemBrandId { get; set; }

    public string? ItemBrand { get; set; } = null!;
    public string BrandName { get; set; } = null!;
    public string TypeOfGood { get; set; } = null!;
    public string Group { get; set; } = null!;
    public string Model { get; set; } = null!;
    public EItemType ItemType { get; set; }  
    public string? BatchNumber { get; set; }

    public decimal Price { get; set; }

    public int WarehouseId { get; set; }

    public string WarehouseName { get; set; }

    public int? BinLocationId { get; set; }

    public string? BinLocationName { get; set; }

    public int? BinLocationCellId { get; set; }

    public string? BinLocationCellName { get; set; }

    public decimal OnHand { get; set; }

    public decimal MinimumStock { get; set; }
    
    public int? PictureId { get; set; }
    
    public List<ItemWarehouseAsset>? Assets { get; set; } = [];
}