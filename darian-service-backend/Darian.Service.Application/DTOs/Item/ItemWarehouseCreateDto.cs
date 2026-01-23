namespace Darian.Service.Application.DTOs.Item;

public class ItemWarehouseCreateDto
{
    public int ItemId { get; set; }

    public string? BatchNumber { get; set; }
    
    public int WarehouseId { get; set; }

    public int? BinLocationId { get; set; }

    public int? BinLocationCellId { get; set; }

    public decimal OnHand { get; set; }

    public decimal MinimumStock { get; set; }
    
    public int? PictureId { get; set; }
    
    public List<ItemWarehouseAssetCreateDto> Assets { get; set; } = [];
}