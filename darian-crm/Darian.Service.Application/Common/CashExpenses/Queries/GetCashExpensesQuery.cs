using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.CashExpenses.Queries;

public class GetCashExpensesQuery(CashExpenseFilter filter) : IQuery<List<CashExpenseGetDto>>
{
    public CashExpenseFilter Filter { get; set; } = filter;
}