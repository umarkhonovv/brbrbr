using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Invoices;

namespace Darian.Service.Application.Common.Invoices.Services;

public interface IInvoicesService
{
    IQueryable<Invoice?> Get(Expression<Func<Invoice, bool>>? predicate = null);
    
    Task<Invoice?> GetById(int id, CancellationToken cancellationToken);
    
    Task<Invoice?> CreateAsync(Invoice invoice, CancellationToken cancellationToken);
    
    Task<Invoice> UpdateAsync(Invoice invoice, CancellationToken cancellationToken);
    
    Task<bool> DeleteAsync(Invoice invoice, CancellationToken cancellationToken);
}