using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.CashAccountTransactions;

public class CashAccountTransactionCreateDto
{
    public int CashAccountId { get; set; }

    public ETransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }

    public int? UserId { get; set; }

    public int SourceTypeId { get; set; }
    public ESourceType SourceType { get; set; }
}
