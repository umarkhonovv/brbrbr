namespace Darian.Service.Application.DTOs.Tools;

public class ToolGetDto
{
    public int Id { get; set; }

    public string Name { get; set; } = default!;

    public int? BrandId { get; set; }
    public string? BrandName { get; set; }

    public decimal Price { get; set; }
    public decimal OnHand { get; set; }

    public ICollection<ToolAssetGetDto> Assets { get; set; } = [];
    public ICollection<ToolLineGetDto> Lines { get; set; } = [];
}