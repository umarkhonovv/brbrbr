using System.Linq.Expressions;
using Darian.Service.Application.Common.Invoices.Services;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Invoices.Service;

public class InvoicesService(IEntityRepositoryBase<Invoice, ApplicationDbContext> repository, ApplicationDbContext applicationDbContext)
    : IInvoicesService
{
    public IQueryable<Invoice?> Get(Expression<Func<Invoice, bool>>? predicate = null)
    {
        return predicate != null
            ? applicationDbContext.Invoices.Include(i => i.DocumentLines)
                .ThenInclude(il => il.Item)
                .ThenInclude(item => item.ItemModel)
                .Include(i => i.DocumentLines)
                .ThenInclude(il => il.Item)
                .ThenInclude(item => item.Brand)
                .Include(i => i.DocumentLines)
                .ThenInclude(il => il.Item)
                .ThenInclude(item => item.Group)
                .Include(i => i.DocumentLines)
                .ThenInclude(il => il.Warehouse)
                .Include(il => il.InvoiceStatus)
                .Include(il => il.User)
                    .ThenInclude(il => il.Role)
                .Include(il => il.Client)
                .AsNoTracking().Where(predicate)
            : applicationDbContext.Invoices
                .Include(i => i.DocumentLines)
                .ThenInclude(il => il.Item)
                .ThenInclude(item => item.ItemModel)
                .Include(i => i.DocumentLines)
                .ThenInclude(il => il.Item)
                .ThenInclude(item => item.Brand)
                .Include(i => i.DocumentLines)
                .ThenInclude(il => il.Item)
                .ThenInclude(item => item.Group)
                .Include(i => i.DocumentLines)
                .ThenInclude(il => il.Warehouse)
                .Include(il => il.InvoiceStatus)
                .Include(il => il.User)
                    .ThenInclude(il => il.Role)
                .Include(il => il.Client)
                .AsNoTracking();
    }

    public async Task<Invoice?> GetById(int id, CancellationToken cancellationToken)
    {
        return await applicationDbContext.Invoices.Include(pa => pa.DocumentLines)
            .AsQueryable()
            .Include(entity => entity.User)
                .ThenInclude(entity => entity.CashAccount)
            .FirstOrDefaultAsync(vp => vp.Id == id, cancellationToken: cancellationToken);
    }

    public Task<Invoice?> CreateAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        if (invoice == null)
            throw new ArgumentNullException(nameof(invoice), "Invoice cannot be null");

        return repository.CreateAsync(invoice, saveChanges: true, cancellationToken: cancellationToken);
    }

    public async Task<Invoice> UpdateAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        if (invoice == null)
            throw new ArgumentNullException(nameof(invoice), "Invoice cannot be null");

        return await repository.UpdateAsync(invoice, saveChanges: true, cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        if (invoice == null)
            throw new ArgumentNullException(nameof(invoice), "Invoice cannot be null");

        var result = await repository.DeleteAsync(invoice, saveChanges: true, cancellationToken: cancellationToken);
        
        return result != null;
    }
}