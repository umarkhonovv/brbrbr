using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.Filter;

public class PurchasesFilterModel : FilterPagination
{
    public string? SupplierName { get; set; }
    
    public EDocStatus? Status { get; set; }
    
    public DateOnly? DocDate { get; set; } 
    
    public DateOnly? DocDueDate { get; set; }
}