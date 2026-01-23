using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Invoices;

public class InvoiceStatus : Entity
{
    public string Name { get; set; } = default!;

    public ICollection<Invoice> Invoices { get; set; } = [];
}