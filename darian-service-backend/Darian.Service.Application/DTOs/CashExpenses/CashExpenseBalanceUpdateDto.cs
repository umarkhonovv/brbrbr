namespace Darian.Service.Application.DTOs.CashExpenses;

public class CashExpenseBalanceUpdateDto
{
    public int Id { get; set; }

    public decimal ExpenseAmount { get; set; }

    public int CreateByUserId { get; set; }

    public DateOnly PostDate { get; set; }
}
