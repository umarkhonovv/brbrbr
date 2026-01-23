using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.CashAccounts.Queries;

public class GetCashAccountsQuery(CashAccountFilter filter) : IQuery<List<CashAccountGetDto>>
{
    public CashAccountFilter Filter { get; set; } = filter;
}