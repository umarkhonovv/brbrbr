using System.Linq.Expressions;
using Darian.Service.Domain.Common.Caching;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Persistence.Caching.Brokers;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Persistence.Repositories;

public class EntityRepositoryBase<TEntity, TContext>(
    ICacheBroker cacheBroker,
    TContext dbContext,
    CacheEntryOptions? cacheEntryOptions = null)
    : IEntityRepositoryBase<TEntity, TContext> where TEntity : class, IEntity where TContext : DbContext
{

    public IQueryable<TEntity?> Get(Expression<Func<TEntity, bool>>? predicate = null, bool asNoTracking = false)
    {
        var initialQuery = dbContext.Set<TEntity>().Where(entity => true);

        if (predicate is not null)
            initialQuery = initialQuery.Where(predicate);

        if (asNoTracking)
            initialQuery = initialQuery.AsNoTracking();

        return initialQuery;
    }

    public async Task<TEntity?> GetByIdAsync(
        int id,
        bool asNoTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        TEntity? foundEntity;

        if (cacheEntryOptions is null ||
            !await cacheBroker.TryGetAsync<TEntity>(id.ToString(), out var cachedEntity, cancellationToken))
        {
            var initialQuery = dbContext.Set<TEntity>().AsQueryable();

            if (asNoTracking)
                initialQuery = initialQuery.AsNoTracking();

            foundEntity = await initialQuery.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

            if (cacheEntryOptions is not null && foundEntity is not null)
                await cacheBroker.SetAsync(foundEntity.Id.ToString(), foundEntity, cacheEntryOptions,
                    cancellationToken);
        }
        else
            foundEntity = cachedEntity;

        return foundEntity;
    }

    public async Task<IList<TEntity>> GetByIdsAsync(
        IEnumerable<int> ids,
        bool asNoTracking = false,
        CancellationToken cancellationToken = default
    )
    {
        var initialQuery = dbContext.Set<TEntity>().Where(entity => ids.Contains(entity.Id));

        if (asNoTracking)
            initialQuery = initialQuery.AsNoTracking();

        return await initialQuery.ToListAsync(cancellationToken: cancellationToken);
    }

    public async Task<TEntity?> CreateAsync(
        TEntity entity,
        bool saveChanges = true,
        CancellationToken cancellationToken = default
    )
    {
        await dbContext.Set<TEntity>().AddAsync(entity, cancellationToken);

        if (cacheEntryOptions is not null)
            await cacheBroker.SetAsync(entity.Id.ToString(), entity, cacheEntryOptions, cancellationToken);

        if (saveChanges)
            await dbContext.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task<bool> CreateRangeAsync(IEnumerable<TEntity> entities, bool saveChanges = true, CancellationToken cancellationToken = default)
    {
        var enumerable = entities as TEntity[] ?? entities.ToArray();
        dbContext.Set<TEntity>().AddRange(enumerable);

        if (cacheEntryOptions is not null)
        {
            foreach (var entity in enumerable)
                await cacheBroker.SetAsync(entity.Id.ToString(), entity, cacheEntryOptions, cancellationToken);
        }

        if (saveChanges)
            return await dbContext.SaveChangesAsync(cancellationToken).ContinueWith(t => t.IsCompletedSuccessfully, cancellationToken);

        return await Task.FromResult(true);
    }

    public async Task<TEntity> UpdateAsync(
        TEntity entity,
        bool saveChanges = true,
        CancellationToken cancellationToken = default
    )
    {
        dbContext.Entry(entity).State = EntityState.Modified;

        dbContext.Set<TEntity>().Update(entity);

        if (cacheEntryOptions is not null)
            await cacheBroker.SetAsync(entity.Id.ToString(), entity, cacheEntryOptions, cancellationToken);

        if (saveChanges)
            await dbContext.SaveChangesAsync(cancellationToken);

        return entity;
    }


    public async Task<TEntity?> DeleteAsync(
        TEntity entity,
        bool saveChanges = true,
        CancellationToken cancellationToken = default
    )
    {
        dbContext.Set<TEntity>().Remove(entity);

        if (cacheEntryOptions is not null)
            await cacheBroker.DeleteAsync(entity.Id.ToString(), cancellationToken);

        if (saveChanges)
            await dbContext.SaveChangesAsync(cancellationToken);

        return entity;
    }


    public async Task<TEntity?> DeleteByIdAsync(
        int id,
        bool saveChanges = true,
        CancellationToken cancellationToken = default
    )
    {
        var entity = await dbContext.Set<TEntity>().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken) ??
                     throw new InvalidOperationException();

        dbContext.Set<TEntity>().Remove(entity);

        if (cacheEntryOptions is not null)
            await cacheBroker.DeleteAsync(entity.Id.ToString(), cancellationToken);

        if (saveChanges)
            await dbContext.SaveChangesAsync(cancellationToken);

        return entity;
    }
}