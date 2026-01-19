namespace Darian.Service.Application.DTOs.Users;

public class UserUpdateDto
{
    public int Id { get; set; }
    
    public string FirstName { get; set; } = null!;
    
    public string? LastName { get; set; }
    
    public string? Email { get; set; }
    
    public string? PhoneNumber { get; set; }

    public int RoleId { get; set; }
    
    public int StatusId { get; set; }
    
    public int? BranchId { get; set; }
    
    public string UserName { get; set; } = null!;
    
    public string Password { get; set; } = null!;
    
    public int? WorkerId { get; set; }

    public int? CashAccountId { get; set; }

    //public bool IsActive { get; set; } = true;
}