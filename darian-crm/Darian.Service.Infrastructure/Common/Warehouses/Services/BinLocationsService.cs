using System.Linq.Expressions;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Warehouses.Services;

public class BinLocationsService(IEntityRepositoryBase<BinLocation, ApplicationDbContext> repository) : IBinLocationsService
{
    public IQueryable<BinLocation?> Get(Expression<Func<BinLocation, bool>>? predicate = null)
    {
        return repository.Get(predicate);
    }

    public async Task<BinLocation?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<BinLocation?> CreateAsync(BinLocation binLocation, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(binLocation, cancellationToken: cancellationToken);
    }

    public async Task<BinLocation?> UpdateAsync(BinLocation binLocation, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(binLocation, cancellationToken: cancellationToken);
    }

    public async Task<BinLocation?> DeleteAsync(BinLocation binLocation, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(binLocation, cancellationToken: cancellationToken);
    }

    public async Task<BinLocation?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
    }
}