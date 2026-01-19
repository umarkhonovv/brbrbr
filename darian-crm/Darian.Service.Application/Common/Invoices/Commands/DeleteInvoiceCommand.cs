using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Invoices.Commands;

public class DeleteInvoiceCommand(int id) : ICommand<bool>
{
    public int InvoiceId { get; set; } = id;
}