using Darian.Service.Domain.Identity;

namespace Darian.Service.Persistence.Repositories.Identity;

public interface IRefreshTokenRepository
{
    ValueTask<RefreshToken> CreateAsync(
        RefreshToken refreshToken, 
        bool saveChanges = true, 
        CancellationToken cancellationToken = default);

    ValueTask<RefreshToken?> GetByValueAsync(
        string refreshTokenValue, 
        CancellationToken cancellationToken = default);

    ValueTask RemoveAsync(
        string refreshTokenValue, 
        CancellationToken cancellationToken = default);
}
