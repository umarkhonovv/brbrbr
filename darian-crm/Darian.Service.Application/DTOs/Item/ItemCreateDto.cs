using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Item;

public class ItemCreateDto
{
    public EItemType ItemType { get; set; }

    public int? BrandId { get; set; }

    public string? Model { get; set; }

    public decimal? Price { get; set; }

    public decimal InstallmentPrice { get; set; }

    public ECurrency? Currency { get; set; }

    public decimal MinQuantity { get; set; } = 1;

    public int? GroupId { get; set; }

    public string? SerialNumber { get; set; }

    public string? BatchNumber { get; set; }

    public string? TypeOfGood { get; set; }

    public List<ItemAssetDto> Assets { get; set; } = [];
}