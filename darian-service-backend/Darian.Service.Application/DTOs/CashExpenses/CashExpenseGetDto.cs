namespace Darian.Service.Application.DTOs.CashExpenses;

public class CashExpenseGetDto
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public int CashAccountId { get; set; }
    public string CashAccountName { get; set; } = default!;

    public ICollection<CashExpenseLineGetDto> Lines { get; set; } = [];
}