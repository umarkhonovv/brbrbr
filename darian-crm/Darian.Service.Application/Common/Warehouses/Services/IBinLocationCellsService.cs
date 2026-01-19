using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Application.Common.Warehouses.Services;

public interface IBinLocationCellsService
{
    IQueryable<BinLocationCell?> Get(Expression<Func<BinLocationCell, bool>>? predicate = null);
    
    Task<BinLocationCell?> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<BinLocationCell?> CreateAsync(BinLocationCell binLocationCell, CancellationToken cancellationToken);
    
    Task<BinLocationCell?> UpdateAsync(BinLocationCell binLocationCell, CancellationToken cancellationToken);
    
    Task<BinLocationCell?> DeleteAsync(BinLocationCell binLocationCell, CancellationToken cancellationToken);
    
    Task<BinLocationCell?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}