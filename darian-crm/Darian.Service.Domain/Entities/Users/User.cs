using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.CashAccounts;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Installments;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Tasks;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.Users;

public class User : AuditableEntity
{
    public string FirstName { get; set; } = null!;
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }

    public int RoleId { get; set; }
    public UserRole Role { get; set; } = null!;

    public int StatusId { get; set; }
    public UserStatus Status { get; set; } = null!;

    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }

    public string UserName { get; set; } = null!; 
    public string Password { get; set; } = null!;

    public Worker? Worker { get; set; }

    public int? CashAccountId { get; set; }
    public CashAccount? CashAccount { get; set; }

    public ICollection<Installment> Installments { get; set; } = [];
    public ICollection<CashExpenseLine> CashExpenseLines { get; set; } = [];
    public ICollection<ClientRequestComment> RequestComments { get; set; } = [];
    public ICollection<ClientRequestDraftComment> RequestDraftComments { get; set; } = [];
    //
    public ICollection<TaskEntity> Tasks { get; set; } = [];
    public ICollection<TaskComment> TaskComments { get; set; } = [];

    public bool IsActive { get; set; } = true;

    public DateTime? LastLogin { get; set; }
}