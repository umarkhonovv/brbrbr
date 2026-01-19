using System.Linq.Expressions;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Warehouses.Services;

public class BinLocationCellsService(IEntityRepositoryBase<BinLocationCell, ApplicationDbContext> repository) : IBinLocationCellsService
{
    public IQueryable<BinLocationCell?> Get(Expression<Func<BinLocationCell, bool>>? predicate = null)
    {
        return repository.Get(predicate);
    }

    public async Task<BinLocationCell?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<BinLocationCell?> CreateAsync(BinLocationCell binLocationCell, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(binLocationCell, cancellationToken: cancellationToken);
    }

    public async Task<BinLocationCell?> UpdateAsync(BinLocationCell binLocationCell, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(binLocationCell, cancellationToken: cancellationToken);
    }

    public async Task<BinLocationCell?> DeleteAsync(BinLocationCell binLocationCell, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(binLocationCell, cancellationToken: cancellationToken);
    }

    public async Task<BinLocationCell?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
    }
}