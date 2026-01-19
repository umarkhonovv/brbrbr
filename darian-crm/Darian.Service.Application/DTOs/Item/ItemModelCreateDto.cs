namespace Darian.Service.Application.DTOs.Item;

public class ItemModelCreateDto
{
    public string Name { get; set; } = null!;

    public int? BrandId { get; set; }
}