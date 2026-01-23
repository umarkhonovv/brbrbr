namespace Darian.Service.Domain.Identity;

public class SignInDetails
{
    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;
    
    public string? DeviceId { get; set; }
}