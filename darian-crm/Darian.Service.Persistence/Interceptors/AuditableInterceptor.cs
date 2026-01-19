using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Darian.Service.Persistence.Interceptors;

public class AuditableInterceptor(IUserContext userContext) : SaveChangesInterceptor
{
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var entries = eventData.Context?.ChangeTracker
            .Entries<IAuditableEntity>()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified)
            .ToList() ?? [];

        var userId = userContext.GetRequiredUserId();
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.State is EntityState.Added)
            {
                entry.Entity.CreatedTime = now;
                entry.Entity.CreatedById = userId;
                continue;
            }

            entry.Entity.ModifiedTime = now;
            entry.Entity.ModifiedById = userId;
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}