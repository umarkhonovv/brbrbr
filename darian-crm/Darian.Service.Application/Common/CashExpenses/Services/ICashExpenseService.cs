using Darian.Service.Domain.Entities.CashExpenses;
using System.Linq.Expressions;

namespace Darian.Service.Application.Common.CashExpenses.Services;

public interface ICashExpenseService
{
    IQueryable<CashExpense> GetExpenses(
        Expression<Func<CashExpense, bool>>? predicate = default,
        bool asNoTracking = true
        );


    IQueryable<CashExpenseLine> GetLines(
        Expression<Func<CashExpenseLine, bool>>? predicate = default,
        bool asNoTracking = true
        );
}