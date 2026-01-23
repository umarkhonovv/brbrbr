using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Invoices;

public class InvoiceCreateDto
{
    public int ClientId { get; set; }
    
    public DateTimeOffset DocDate { get; set; }
    
    public DateTimeOffset? DocDueDate { get; set; }

    public string? Comments { get; set; }
    
    public ECurrency? DocCurrency { get; set; }

    public int InvoiceStatusId { get; set; }

    public int UserId { get; set; }
    
    public List<InvoiceLineCreateDto> DocumentLines { get; set; } = [];
}