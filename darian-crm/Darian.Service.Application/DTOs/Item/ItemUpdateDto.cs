using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Item;

public class ItemUpdateDto
{
    public int Id { get; set; }
    
    public int? BrandId { get; set; }
    
    public string? Model { get; set; }

    public decimal? Price { get; set; }
    
    public decimal InstallmentPrice { get; set; }

    public int? GroupId { get; set; }
    
    public ECurrency? Currency { get; set; }

    public decimal MinQuantity { get; set; } = 1;

    public string? TypeOfGood { get; set; }
    
    public List<ItemAssetUpdateDto> Assets { get; set; } = [];
}