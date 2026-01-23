using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.CashAccountTransactions;

public class CashAccountTransactionLine : Entity
{
    public ETransactionType TransactionType { get; set; }

    public decimal Amount { get; set; }

    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    public int SourceTypeId { get; set; }
    public ESourceType SourceType { get; set; } = default!;

    public int CashAccountTransactionId { get; set; }
    public CashAccountTransaction CashAccountTransaction { get; set; } = default!;

    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = default!;
}
