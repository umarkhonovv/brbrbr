namespace Darian.Service.Application.DTOs.Tools;

public class ToolCreateDto
{
    public string Name { get; set; } = default!;

    public int? BrandId { get; set; }

    public decimal Price { get; set; }
    public decimal OnHand { get; set; }

    public ICollection<ToolAssetCreateDto> Assets { get; set; } = [];
    public ICollection<ToolLineCreate> Lines { get; set; } = [];
}