using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Purchases;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Domain.Entities.Warehouses;

public class BinLocation : Entity
{
    public string Name { get; set; } = null!;
    
    public string Code { get; set; } = null!;
    
    public int? WarehouseId { get; set; }
    
    public Warehouse? Warehouse { get; set; }
    
    public List<BinLocationCell> Cells { get; set; } = [];
    
    public List<ItemWarehouse> ItemWarehouses { get; set; } = [];
    
    public List<WriteOff>? WriteOffs { get; set; } = [];
    
    public List<PurchaseDocumentLine> PurchaseDocumentLines { get; set; } = [];
}
