using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.CashExpenses.Queries;

public class GetCashExpenseLinesQuery(CashExpenseLineFilter filter) : IQuery<List<CashExpenseLineGetDto>>
{
    public CashExpenseLineFilter Filter { get; set; } = filter;
}