namespace Darian.Service.Application.DTOs.Identity;

public class UserDto
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Role { get; set; } = null!;

    public int? WorkerId { get; set; }

    public int? BranchId { get; set; }

    public string? BranchName { get; set; }
}