namespace Darian.Service.Application.Filter;

public class ItemWarehouseFilterModel : FilterPagination
{
    public string? Name { get; set; }

    public int? ItemId { get; set; }
    public string? ItemCode { get; set; }
    public string? ItemName { get; set; }
    public string? TypeOfGood { get; set; }

    public int? ItemGroupId { get; set; }
    public string? ItemGroup { get; set; }

    public int? ItemBrandId { get; set; }
    public string? ItemBrand { get; set; }

    public int? WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public string? WarehouseCode { get; set; }

    public int? BinLocationId { get; set; }
    public string? BinLocationName { get; set; }
    public string? BinLocationCode { get; set; }

    public string? BatchNumber { get; set; }
}