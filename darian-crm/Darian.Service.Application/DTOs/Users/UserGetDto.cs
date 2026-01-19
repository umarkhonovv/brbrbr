namespace Darian.Service.Application.DTOs.Users;

public class UserGetDto
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public int StatusId { get; set; }

    public string Status { get; set; } = null!;

    public int? BranchId { get; set; }

    public string? BranchName { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    //public bool IsActive { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTime? LastLogin { get; set; }

    public int? WorkerId { get; set; }

    public string? WorkerFullName { get; set; }

    public int? CashAccountId { get; set; }
    public string? CashAccountName { get; set; }
    public decimal? CashAccountBalance { get; set; }
}