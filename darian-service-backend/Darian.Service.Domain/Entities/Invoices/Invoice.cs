using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.Invoices;

public class Invoice : AuditableEntity
{
    public int DocNum { get; set; }

    public EDocStatus DocStatus { get; set; }

    public int ClientId { get; set; }

    public Client Client { get; set; } = null!; // ✅ Navigation to Company
    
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
    public User? User { get; set; }

    public int InvoiceStatusId { get; set; } = 1;
    public InvoiceStatus InvoiceStatus { get; set; } = default!;

    // ✅ Navigation property for related lines
    public ICollection<InvoiceLines> DocumentLines { get; set; } = new List<InvoiceLines>();
}