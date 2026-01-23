using Darian.Service.Application.Common.CashExpenses.Services;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.CashExpenses.Services;

public class CashExpenseService(
    IEntityRepositoryBase<CashExpense, ApplicationDbContext> expenseRepo,
    IEntityRepositoryBase<CashExpenseLine, ApplicationDbContext> lineRepo
    ) : ICashExpenseService
{
    public IQueryable<CashExpense> GetExpenses(
        Expression<Func<CashExpense, bool>>? predicate = null,
        bool asNoTracking = true
        )
    {
        var query = expenseRepo.Get(predicate, asNoTracking);
        return query;
    }

    public IQueryable<CashExpenseLine> GetLines(
        Expression<Func<CashExpenseLine, bool>>? predicate = null,
        bool asNoTracking = true
        )
    {
        var query = lineRepo.Get(predicate, asNoTracking);
        return query;
    }
}