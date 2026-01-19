using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Infrastructure.Helpers;

public static class AuditExtension
{
    public static IQueryable<T> IncludeAuditLogs<T>(this IQueryable<T> query)
        where T : class, IAuditableEntity
    {
        var entityTypeName = typeof(T).Name;

        return query;
    }
}