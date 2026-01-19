using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Suppliers;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.Purchases;

public class PurchaseDocument : AuditableEntity
{
    public int DocNum { get; set; }
    
    public int SupplierId { get; set; }
    
    public Supplier Supplier { get; set; } = null!;
    
    public int? SalesPersonCode { get; set; }
 
    public decimal DocTotal { get; set; }
    
    public EDocStatus DocStatus { get; set; }
    
    public ECurrency DocCurrency { get; set; } 
    
    public DateOnly DocDueDate { get; set; }
    
    public DateOnly DocDate { get; set; }
    
    public string Comments { get; set; } = null!;
    
    public EDocObjectType DocObjectType { get; set; }
    
    public List<PurchaseDocumentLine> DocumentLines { get; set; } = [];
}