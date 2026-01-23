using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Items;

public class ItemBrand : Entity
{
    public string Name { get; set; } = null!;

    public ICollection<Item> Items { get; set; } = [];
    
    public ICollection<ItemModel> ItemModels { get; set; } = [];
}