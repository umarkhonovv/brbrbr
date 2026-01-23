using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.CashTransactions.Queries;

public class GetCashAccountTransactionsQuery(CashAccountTransactionFilterModel filter) : IQuery<List<CashAccountTransactionGetDto>>
{
    public CashAccountTransactionFilterModel Filter { get; set; } = filter;
}
