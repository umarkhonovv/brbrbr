using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Invoices;

public class InvoiceLineUpdateDto
{
    public int Id { get; set; }

    public int LineNum { get; set; }
    
    public int ItemId { get; set; }

    public int WarehouseId { get; set; }
    
    public int Quantity { get; set; }
    
    public decimal Price { get; set; }
    
    public ECurrency Currency { get; set; }
}