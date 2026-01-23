using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.CashAccounts;

namespace Darian.Service.Domain.Entities.CashAccountTransactions;

public class CashAccountTransaction : Entity
{
    public int CashAccountId { get; set; }
    public CashAccount CashAccount { get; set; } = default!;

    public ICollection<CashAccountTransactionLine> Lines { get; set; } = [];
}
