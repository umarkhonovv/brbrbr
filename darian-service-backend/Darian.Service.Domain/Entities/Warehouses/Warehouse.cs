using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Purchases;
using Darian.Service.Domain.Entities.Usages;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Domain.Entities.Warehouses;

public class Warehouse : AuditableEntity
{
    public string Name { get; set; } = null!;
    
    public string Code { get; set; } = null!;
    
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }
    
    public List<UsageItem> UsageItems { get; set; } = [];
    
    public List<BinLocation> BinLocations { get; set; } = [];
    
    public List<ItemWarehouse> ItemWarehouses { get; set; } = [];
    
    public List<WriteOff>? WriteOffs { get; set; } = [];
    
    public List<PurchaseDocumentLine> PurchaseDocumentLines { get; set; } = [];
}

