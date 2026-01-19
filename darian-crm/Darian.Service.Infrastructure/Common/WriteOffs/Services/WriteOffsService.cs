using System.Linq.Expressions;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Domain.Entities.Writeoffs;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.WriteOffs.Services;

public class WriteOffsService(ApplicationDbContext applicationDbContext, IEntityRepositoryBase<WriteOff, ApplicationDbContext> repository)
    : IWriteOffsService
{
    public IQueryable<WriteOff> Get(Expression<Func<WriteOff, bool>>? predicate = null)
    {
        var query = applicationDbContext.WriteOffs
            .Include(x => x.Item)
            .ThenInclude(x => x.Group)
            .Include(x => x.Item)
            .ThenInclude(x => x.Brand)
            .Include(x => x.Warehouse)
            .Include(x => x.BinLocation)
            .Include(x => x.BinLocationCell)
            .Include(x => x.WriteOffReason)
            .Include(x => x.WriteOffStatus)
            .AsQueryable();

        if (predicate is not null)
            query = query.Where(predicate);

        return query;
    }

    public async Task<WriteOff?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<WriteOff?> CreateAsync(WriteOff writeOff, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(writeOff, cancellationToken: cancellationToken);
    }

    public async Task<WriteOff?> UpdateAsync(WriteOff writeOff, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(writeOff, cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
        return result is not null;
    }

    public async Task<bool> DeleteAsync(WriteOff writeOff, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(writeOff, cancellationToken: cancellationToken) is not null;
        ;
    }
}