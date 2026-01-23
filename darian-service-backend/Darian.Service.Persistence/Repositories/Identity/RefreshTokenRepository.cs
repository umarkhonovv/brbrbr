using Darian.Service.Domain.Common.Caching;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.Caching.Brokers;

namespace Darian.Service.Persistence.Repositories.Identity;

public class RefreshTokenRepository(ICacheBroker cacheBroker) : IRefreshTokenRepository
{
    public async ValueTask<RefreshToken> CreateAsync(
        RefreshToken refreshToken,
        bool saveChanges = true,
        CancellationToken cancellationToken = default
    )
    {
        var cacheEntryOptions = new CacheEntryOptions(){ AbsoluteExpirationRelativeToNow = refreshToken.ExpiryTime - DateTime.UtcNow};
        await cacheBroker.SetAsync($"{nameof(RefreshToken)}-{refreshToken.Token}", refreshToken, cacheEntryOptions, cancellationToken);

        return refreshToken;
    }

    public ValueTask<RefreshToken?> GetByValueAsync(string refreshTokenValue, CancellationToken cancellationToken = default) =>
        cacheBroker.GetAsync<RefreshToken>($"{nameof(RefreshToken)}-{refreshTokenValue}", cancellationToken: cancellationToken);

    public ValueTask RemoveAsync(string refreshTokenValue, CancellationToken cancellationToken = default) =>
        cacheBroker.DeleteAsync($"{nameof(RefreshToken)}-{refreshTokenValue}", cancellationToken: cancellationToken);
}