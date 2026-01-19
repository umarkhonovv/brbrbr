using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.CashAccounts;

namespace Darian.Service.Domain.Entities.CashExpenses;

public class CashExpense : AuditableEntity
{
    public decimal Amount { get; set; }

    public int CashAccountId { get; set; }
    public CashAccount CashAccount { get; set; } = default!;

    public ICollection<CashExpenseLine> Lines { get; set; } = [];
}