using Darian.Service.Application.DTOs.Invoices;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Invoices.Queries;

public class GetInvoicesQuery(InvoiceFilterModel filter) : IQuery<List<InvoiceGetDto>>
{
    public InvoiceFilterModel Filter { get; set; } = filter;
}