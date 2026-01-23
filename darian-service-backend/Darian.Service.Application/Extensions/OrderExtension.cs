using System.Linq.Expressions;
using System.Net;

namespace Darian.Service.Application.Extensions;

public static class OrderExtension
{
    public static IQueryable<TEntity> ApplyFilter<TEntity>(this IQueryable<TEntity> source, Application.Filter.Filter filter)
    {
        var expression = source.Expression;

        var parameter = Expression.Parameter(typeof(TEntity), "x");

        MemberExpression selector;
        try
        {
            selector = Expression.PropertyOrField(parameter, filter?.OrderBy ?? "Id");
        }
        catch
        {
            throw new InvalidOperationException("Specified property is not found");
        }

        var method = string.Equals(filter?.OrderType ?? "asc", "desc", StringComparison.OrdinalIgnoreCase) ? "OrderByDescending" : "OrderBy";

        expression = Expression.Call(typeof(Queryable), method,
            new Type[] { source.ElementType, selector.Type },
            expression, Expression.Quote(Expression.Lambda(selector, parameter)));

        return source.Provider.CreateQuery<TEntity>(expression);
    }
}
