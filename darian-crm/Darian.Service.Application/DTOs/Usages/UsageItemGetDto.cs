namespace Darian.Service.Application.DTOs.Usages;

public class UsageItemGetDto
{
    public int ItemId { get; set; }
    
    public string ItemBrand { get; set; } = null!;
    
    public string ItemGroup { get; set; } = null!;
    
    public string ItemModel { get; set; } = null!;
    
    public int Quantity { get; set; }
    
    public int UsageId { get; set; } 
    
    public int WarehouseId { get; set; }
 
    public string WarehouseName { get; set; } = default!;

}