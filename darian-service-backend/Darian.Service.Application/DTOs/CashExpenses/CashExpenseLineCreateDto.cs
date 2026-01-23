namespace Darian.Service.Application.DTOs.CashExpenses;

public class CashExpenseLineCreateDto
{
    //public decimal Amount { get; set; }
    public DateOnly PostDate { get; set; }

    public int RequestId { get; set; }

    public int CreateByUserId { get; set; }
}
