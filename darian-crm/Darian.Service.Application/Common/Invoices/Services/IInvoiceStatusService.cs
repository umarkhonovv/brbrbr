using Darian.Service.Domain.Entities.Invoices;
using System.Linq.Expressions;

namespace Darian.Service.Application.Common.Invoices.Services;

public interface IInvoiceStatusService
{
    Task<IEnumerable<InvoiceStatus>> GetAsync(Expression<Func<InvoiceStatus, bool>>? predicate = default, bool asNoTracking = true, CancellationToken cancellationToken = default);
}