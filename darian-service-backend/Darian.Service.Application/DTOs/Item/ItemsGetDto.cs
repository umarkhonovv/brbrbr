using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Item;

public class ItemsGetDto
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public EItemType ItemType { get; set; }

    public int? BrandId { get; set; }

    public string? BrandName { get; set; }

    public string? TypeOfGood { get; set; }
    
    public int? ModelId { get; set; }
    public string? Model { get; set; } = null!;

    public decimal? Price { get; set; }

    public decimal InstallmentPrice { get; set; }

    public int? GroupId { get; set; }

    public string? Group { get; set; }

    public string? SerialNumber { get; set; }

    public string? BatchNumber { get; set; }

    public ECurrency? Currency { get; set; }

    public decimal MinQuantity { get; set; } = 1;

    public List<ItemAsset> Assets { get; set; } = [];
}