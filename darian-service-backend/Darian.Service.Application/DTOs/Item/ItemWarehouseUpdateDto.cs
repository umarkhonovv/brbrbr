namespace Darian.Service.Application.DTOs.Item;

public class ItemWarehouseUpdateDto 
{
    public int Id { get; set; }
    
    public decimal MinimumStock { get; set; }
    
    public int? PictureId { get; set; }
    
    public List<ItemWarehouseAssetUpdateDto>? Assets { get; set; } = [];
}