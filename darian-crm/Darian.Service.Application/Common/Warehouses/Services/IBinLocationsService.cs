using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Application.Common.Warehouses.Services;

public interface IBinLocationsService
{
    IQueryable<BinLocation?> Get(Expression<Func<BinLocation, bool>>? predicate = null);
    
    Task<BinLocation?> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<BinLocation?> CreateAsync(BinLocation binLocation, CancellationToken cancellationToken);
    
    Task<BinLocation?> UpdateAsync(BinLocation binLocation, CancellationToken cancellationToken);
    
    Task<BinLocation?> DeleteAsync(BinLocation binLocation, CancellationToken cancellationToken);
    
    Task<BinLocation?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}