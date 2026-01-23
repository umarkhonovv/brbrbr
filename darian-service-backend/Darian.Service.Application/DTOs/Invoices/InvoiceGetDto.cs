using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Invoices;

public class InvoiceGetDto
{
    public int Id { get; set; }
    
    public int DocNum { get; set; }
    
    public EDocStatus DocStatus { get; set; }
    
    public int ClientId { get; set; }
    
    public string ClientName { get; set; } = default!;
    
    public DateTimeOffset DocDate { get; set; }
    
    public DateTimeOffset? DocDueDate { get; set; }
    
    public string? Comments { get; set; }
    
    public ECurrency? DocCurrency { get; set; }
    
    public decimal DocTotal { get; set; }
    
    public decimal DocTotalFc { get; set; }

    public decimal DocRate { get; set; } = 1.0m;

    public decimal PaidTotal { get; set; } = 0.0m;

    public decimal PaidTotalFc { get; set; } = 0.0m;

    public decimal OpenAmount { get; set; } = 0.0m;

    public decimal OpenAmountFc { get; set; } = 0.0m;

    public int? UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? UserName { get; set; }
    public string? RoleName { get; set; }

    public decimal InvoiceStatusId { get; set; }
    public string InvioceStatusName { get; set; } = default!;

    public ICollection<InvoiceLineGetDto> DocumentLines { get; set; } = new List<InvoiceLineGetDto>();
}