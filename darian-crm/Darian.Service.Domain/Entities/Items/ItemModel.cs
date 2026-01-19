using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Items;

public class ItemModel : Entity
{
    public string Name { get; set; } = null!;
    
    public int? BrandId { get; set; }
    
    public ItemBrand? Brand { get; set; }
    
    public ICollection<Item> Items { get; set; } = [];
}