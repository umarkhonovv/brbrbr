using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.Invoices;

public class InvoiceLines : AuditableEntity
{
    public int LineNum { get; set; }
    
    public int ItemId { get; set; }
    
    public Item Item { get; set; } = null!;
    
    public int Quantity { get; set; }
    
    public decimal Price { get; set; }
    
    public decimal LineTotal { get; set; }
    
    public decimal LineTotalFc { get; set; }
    
    public ECurrency Currency { get; set; }
    
    public int WarehouseId { get; set; }
    
    public Warehouse Warehouse { get; set; } = null!;
    
    // ✅ Foreign key and navigation property
    public int InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
}