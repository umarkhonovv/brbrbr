using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Darian.Service.Persistence.Interceptors;

public class SoftDeletedInterceptor(IUserContext userContext) : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        var entries = eventData.Context?.ChangeTracker
            .Entries<ISoftDeletedEntity>()
            .Where(entity => entity.State is EntityState.Deleted)
            .ToList();

        var userId = userContext.GetRequiredUserId();
        var now = DateTimeOffset.UtcNow;

        foreach(var entry in entries)
        {
            entry.State = EntityState.Modified;
            entry.Entity.CanceledTime = now;
            entry.Entity.IsCanceled = true;
            entry.Entity.CanceledById = userId;
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}