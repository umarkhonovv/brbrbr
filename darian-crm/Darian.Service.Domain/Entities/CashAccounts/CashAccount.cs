using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Domain.Entities.CashAccountTransactions;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.CashAccounts;

public class CashAccount : AuditableEntity
{
    public string AccountName { get; set; } = default!;

    public decimal Balance { get; set; }

    public CashExpense? CashExpense { get; set; }
    public CashAccountTransaction CashAccountTransaction { get; set; } = default!;

    public ICollection<Worker> Workers { get; set; } = [];
    public ICollection<User> Users { get; set; } = [];
}