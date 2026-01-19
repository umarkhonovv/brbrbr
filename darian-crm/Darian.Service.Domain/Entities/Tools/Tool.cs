using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Tools;

public class Tool : AuditableEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;

    public int? BrandId { get; set; }
    public ToolBrand? Brand { get; set; }

    public decimal Price { get; set; }
    public decimal OnHand { get; set; }

    public ICollection<ToolAsset> Assets { get; set; } = [];
    public ICollection<ToolLine> Lines { get; set; } = [];
}