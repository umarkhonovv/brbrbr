using Darian.Service.Application.DTOs.Requests;

namespace Darian.Service.Application.DTOs.CashExpenses;

public class CashExpenseLineGetDto
{
    public int Id { get; set; }

    public decimal Amount { get; set; }
    public DateOnly PostDate { get; set; }

    public decimal CashAccountBeforeBalance { get; set; }
    public decimal CashAccountAfterBalance { get; set; }

    public int? CreateByUserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? UserName { get; set; }
    public string? RoleName { get; set; }

    public int? RequestId { get; set; }
    public RequestGetDto? Request { get; set; }

    public int CashExpenseId { get; set; }
}