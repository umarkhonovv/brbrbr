using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.CashExpenses;

public class CashExpenseLine : Entity
{
    public decimal Amount { get; set; }
    public DateOnly PostDate { get; set; }

    public decimal CashAccountBeforeBalance { get; set; }
    public decimal CashAccountAfterBalance { get; set; }

    public int? CreateByUserId { get; set; }
    public User? CreateByUser { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    public int? WorkerId { get; set; }
    public Worker? Worker { get; set; }

    public int? RequestId { get; set; }
    public ClientRequest? Request { get; set; }

    public int CashExpenseId { get; set; }
    public CashExpense CashExpense { get; set; } = default!;
}