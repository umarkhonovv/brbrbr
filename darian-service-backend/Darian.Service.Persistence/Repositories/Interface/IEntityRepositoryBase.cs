using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Persistence.Repositories.Interface;

public interface IEntityRepositoryBase<TEntity, TContext>
{
    
    IQueryable<TEntity?> Get(Expression<Func<TEntity, bool>>? predicate = null, bool asNoTracking = false);

    Task<TEntity?> GetByIdAsync(int id, bool asNoTracking = false, CancellationToken cancellationToken = default);

    Task<IList<TEntity>> GetByIdsAsync(IEnumerable<int> ids, bool asNoTracking = false, CancellationToken cancellationToken = default);

    Task<TEntity?> CreateAsync(TEntity entity, bool saveChanges = true, CancellationToken cancellationToken = default);
    
    Task<bool> CreateRangeAsync(IEnumerable<TEntity> entities, bool saveChanges = true, CancellationToken cancellationToken = default);
    
    Task<TEntity> UpdateAsync(TEntity entity, bool saveChanges = true, CancellationToken cancellationToken = default);

    Task<TEntity?> DeleteAsync(TEntity entity, bool saveChanges = true, CancellationToken cancellationToken = default);

    Task<TEntity?> DeleteByIdAsync(int id, bool saveChanges = true, CancellationToken cancellationToken = default);
}