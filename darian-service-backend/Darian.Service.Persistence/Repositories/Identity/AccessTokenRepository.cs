using Darian.Service.Domain.Common.Caching;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.Caching.Brokers;

namespace Darian.Service.Persistence.Repositories.Identity;

public class AccessTokenRepository(ICacheBroker cacheBroker) : IAccessTokenRepository
{
    public async ValueTask<AccessToken> CreateAsync(AccessToken accessToken, bool saveChanges = true,
        CancellationToken cancellationToken = default)
    {
        var cacheEntryOptions = new CacheEntryOptions
            { AbsoluteExpirationRelativeToNow = accessToken.ExpiryTime - DateTime.UtcNow };
        await cacheBroker.SetAsync(accessToken.Id.ToString(), accessToken, cacheEntryOptions, cancellationToken);

        return accessToken;
    }

    public ValueTask<AccessToken?> GetByIdAsync(Guid accessTokenId, CancellationToken cancellationToken = default)
    {
        return cacheBroker.GetAsync<AccessToken>(accessTokenId.ToString(), cancellationToken);
    }

    public async ValueTask<AccessToken> UpdateAsync(AccessToken accessToken,
        CancellationToken cancellationToken = default)
    {
        var cacheEntryOptions = new CacheEntryOptions
            { AbsoluteExpirationRelativeToNow = accessToken.ExpiryTime - DateTimeOffset.UtcNow };
        await cacheBroker.SetAsync(accessToken.Id.ToString(), accessToken, cacheEntryOptions, cancellationToken);

        return accessToken;
    }

    public async ValueTask<AccessToken?> DeleteByIdAsync(Guid accessTokenId,
        CancellationToken cancellationToken = default)
    {
        var foundAccessToken = await cacheBroker.GetAsync<AccessToken>(accessTokenId.ToString(), cancellationToken);
        await cacheBroker.DeleteAsync(accessTokenId.ToString(), cancellationToken);

        return foundAccessToken;
    }
}