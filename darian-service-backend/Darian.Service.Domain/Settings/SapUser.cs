namespace Darian.Service.Domain.Settings;

public class SapUser
{
    public string CompanyDB { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public int Language { get; set; }

    public string BaseUri { get; set; } = null!;
}