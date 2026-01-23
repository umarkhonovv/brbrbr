using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Domain.Entities.Specifications;

public class SpecificationLine : AuditableEntity
{
    public decimal Quantity { get; set; }
    
    public int ItemId { get; set; }
    
    public Item Item { get; set; } = default!;

    public int? SpecificationId { get; set; }
    
    public Specification? Specification { get; set; }
}