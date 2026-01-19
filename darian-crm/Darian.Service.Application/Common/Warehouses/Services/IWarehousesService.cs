using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Application.Common.Warehouses.Services;

public interface IWarehousesService
{
    IQueryable<Warehouse?> Get(Expression<Func<Warehouse, bool>>? predicate = null);
    
    Task<Warehouse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<Warehouse?> CreateAsync(Warehouse warehouse, CancellationToken cancellationToken);
    
    Task<Warehouse?> UpdateAsync(Warehouse warehouse, CancellationToken cancellationToken);
    
    Task<Warehouse?> DeleteAsync(Warehouse warehouse, CancellationToken cancellationToken);
    
    Task<Warehouse?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}