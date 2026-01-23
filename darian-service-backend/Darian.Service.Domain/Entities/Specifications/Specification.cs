using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Domain.Entities.Specifications;

public class Specification : AuditableEntity
{
    public decimal Quantity { get; set; } = 1;

    public int ItemId { get; set; }
    public Item Item { get; set; } = default!;

    public ICollection<SpecificationAsset> Assets { get; set; } = [];

    public ICollection<SpecificationLine> Lines { get; set; } = [];
}