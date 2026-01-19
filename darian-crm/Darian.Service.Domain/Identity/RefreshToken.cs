namespace Darian.Service.Domain.Identity;

/// <summary>
///     Represents refresh token
/// </summary>
public class RefreshToken
{
    public Guid Id { get; set; }

    public string Token { get; set; } = default!;

    public DateTime ExpiryTime { get; set; }

    public bool EnableExtendedExpiryTime { get; set; }
}