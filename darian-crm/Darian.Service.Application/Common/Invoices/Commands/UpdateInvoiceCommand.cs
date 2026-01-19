using Darian.Service.Application.DTOs.Invoices;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Invoices;

namespace Darian.Service.Application.Common.Invoices.Commands;

public class UpdateInvoiceCommand(InvoiceUpdateDto invoiceUpdateDto) : ICommand<(Invoice invoice, RequestWarningGetDto? warning)>
{
    public InvoiceUpdateDto InvoiceUpdateDto { get; set; } = invoiceUpdateDto;
}