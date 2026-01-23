namespace Darian.Service.Application.DTOs.CashAccountTransactions;

public class CashAccountTransactionGetDtoLine
{
    public string TransactionType { get; set; } = default!;

    public decimal Amount { get; set; }

    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }

    public int? UserId { get; set; }
    public string? UserFirstName { get; set; }
    public string? UserLastName { get; set; }
    public string? UserUserName { get; set; }

    public int SourceTypeId { get; set; }
    public string SourceType { get; set; } = default!;

    public int CashAccountTransactionId { get; set; }

    public int CreatedById { get; set; }
    public string CreatedByFirstName { get; set; } = default!;
    public string? CreatedByLastName { get; set; }
    public string CreatedByUserName { get; set; } = default!;
}
