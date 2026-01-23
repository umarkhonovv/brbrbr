using System.Linq.Expressions;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.Services;

public class WarehousesService(IEntityRepositoryBase<Warehouse, ApplicationDbContext> repository, ApplicationDbContext dbContext) : IWarehousesService
{
    public IQueryable<Warehouse?> Get(Expression<Func<Warehouse, bool>>? predicate = null)
    {
        return repository.Get(predicate);
    }

    public async Task<Warehouse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<Warehouse?> CreateAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(warehouse, cancellationToken: cancellationToken);
    }

    public async Task<Warehouse?> UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(warehouse, cancellationToken: cancellationToken);
    }

    public async Task<Warehouse?> DeleteAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(warehouse, cancellationToken: cancellationToken);
    }

    public Task<Warehouse?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
    }
}