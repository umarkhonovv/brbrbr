namespace Darian.Service.Application.DTOs.Tools;

public class ToolUpdateDto
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    public int? BrandId { get; set; }

    public decimal Price { get; set; }
    public decimal OnHand { get; set; }

    public ICollection<ToolAssetUpdateDto> Assets { get; set; } = [];
    public ICollection<ToolLineUpdateDto> Lines { get; set; } = [];
}