using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Items;

public class UnitOfMeasure : AuditableEntity
{
    public string Name { get; set; } = default!;
    
    public List<Item> Items { get; set; } = [];
}