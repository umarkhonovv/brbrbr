using Darian.Service.Domain.Entities.Suppliers;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.PurchaseDocuments;

public class PurchaseDocumentGetDto
{
    public int Id { get; set; }
    
    public int DocNum { get; set; }
    
    public int SupplierId { get; set; }
    
    public string SupplierName { get; set; } = null!;
 
    public decimal DocTotal { get; set; }
    
    public EDocStatus DocStatus { get; set; }
    
    public ECurrency DocCurrency { get; set; } 
    
    public DateOnly DocDueDate { get; set; }
    
    public DateOnly DocDate { get; set; }
    
    public string Comments { get; set; } = null!;
    
    public EDocObjectType DocObjectType { get; set; }
    
    public List<PurchaseDocumentLinesGetDto> DocumentLines { get; set; } = [];

}