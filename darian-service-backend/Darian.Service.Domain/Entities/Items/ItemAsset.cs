using System.Text.Json.Serialization;
using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Items;

public class ItemAsset: Entity
{
    public string Key { get; set; } = null!;
    
    // Foreign key
    public int? ItemId { get; set; }

    [JsonIgnore]
    // Navigation
    public Item? Item { get; set; } = null!;
}