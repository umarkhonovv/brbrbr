using Darian.Service.Application.DTOs.CashAccounts;

namespace Darian.Service.Application.DTOs.CashAccountTransactions;

public class CashAccountTransactionGetDto
{
    public int Id { get; set; }

    public int CashAccountId { get; set; }
    public string CashAccount { get; set; } = default!;
    public decimal CashAccountBalance { get; set; }

    public ICollection<CashAccountTransactionGetDtoLine> Lines { get; set; } = [];
}
