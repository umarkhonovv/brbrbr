using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.Invoices.Service;

public class InvoiceStatusService(
    IEntityRepositoryBase<InvoiceStatus, ApplicationDbContext> repository
    ) : IInvoiceStatusService
{
    public async Task<IEnumerable<InvoiceStatus>> GetAsync(
        Expression<Func<InvoiceStatus, bool>>? predicate = null,
        bool asNoTracking = true,
        CancellationToken cancellationToken = default
        )
    {
        var query = repository.Get(predicate: predicate, asNoTracking: asNoTracking);
        query = query.OrderByDescending(entity => entity!.Id);

        return await query.ToListAsync(cancellationToken)!;
    }
}