using Darian.Service.Domain.Common.Entities;
using Newtonsoft.Json;

namespace Darian.Service.Domain.Entities.Items;

public class ItemWarehouseAsset : Entity
{
    public string Key { get; set; } = null!;
    
    // Foreign key
    public int? ItemWarehouseId { get; set; }

    [JsonIgnore]
    // Navigation
    public ItemWarehouse? ItemWarehouse { get; set; } = null!;
}