namespace Darian.Service.Application.DTOs.Invoices;

public class InvoiceUpdateDto
{
    public int Id { get; set; }
    
    public DateTimeOffset? DocDueDate { get; set; }
    
    public string? Comments { get; set; }

    public int InvoiceStatusId { get; set; }

    public List<InvoiceLineUpdateDto> DocumentLines { get; set; } = [];
}