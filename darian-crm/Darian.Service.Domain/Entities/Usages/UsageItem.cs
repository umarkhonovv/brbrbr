using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Domain.Entities.Usages;

public class UsageItem : Entity
{
    public int ItemId { get; set; }
    
    public Item Item { get; set; } = null!;
    
    public int Quantity { get; set; }
    
    public int UsageId { get; set; }        
    
    public Usage Usage { get; set; } = null!; 
    
    public int WarehouseId { get; set; }
 
    public Warehouse Warehouse { get; set; } = default!;
}