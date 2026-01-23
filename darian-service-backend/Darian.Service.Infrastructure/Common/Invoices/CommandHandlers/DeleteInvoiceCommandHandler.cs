using Darian.Service.Application.Common.Invoices.Commands;
using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Infrastructure.Common.Invoices.CommandHandlers;

public class DeleteInvoiceCommandHandler(IInvoicesService invoicesService) : ICommandHandler<DeleteInvoiceCommand, bool>
{
    public async Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoice = await invoicesService.GetById(request.InvoiceId, cancellationToken);
        
        if (invoice is null)
            throw new InvalidOperationException($"Invoice with id {request.InvoiceId} not found.");
        
        return await invoicesService.DeleteAsync(invoice, cancellationToken);
    }
}