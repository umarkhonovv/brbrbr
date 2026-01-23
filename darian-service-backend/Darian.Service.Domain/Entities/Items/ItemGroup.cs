using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Items;

public class ItemGroup : Entity
{
    public string Name { get; set; } = null!;
    
    public ICollection<Item> Items { get; set; } = [];
    
}