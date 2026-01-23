namespace Darian.Service.Application.Models;

public class Tokens
{
    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int EmployeeId { get; set; } 
    
    public string Role { get; set; } = null!;
    
    public int? WorkerId { get; set; }
    
    public int? BranchId { get; set; }
    
    public string? BranchName { get; set; } 
    
    public string AccessToken { get; set; } = null!;
    
    public string RefreshToken { get; set; } = null!;
    
}