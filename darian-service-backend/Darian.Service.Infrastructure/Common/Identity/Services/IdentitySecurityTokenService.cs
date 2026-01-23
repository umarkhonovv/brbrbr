using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.Repositories.Identity;
using FluentValidation;
using ValidationException = System.ComponentModel.DataAnnotations.ValidationException;

namespace Darian.Service.Infrastructure.Common.Identity.Services;

/// <summary>
/// Service for managing access tokens using an access token repository.
/// </summary>
public class IdentitySecurityTokenService(
    IAccessTokenRepository accessTokenRepository, 
    IRefreshTokenRepository refreshTokenRepository,
    IValidator<RefreshToken> refreshTokenValidator) : 
    IIdentitySecurityTokenService
{
    public ValueTask<AccessToken> CreateAccessTokenAsync(AccessToken accessToken, bool saveChanges = true, CancellationToken cancellationToken = default)
    {
        return accessTokenRepository.CreateAsync(accessToken, saveChanges, cancellationToken);
    }

    public ValueTask<RefreshToken> CreateRefreshTokenAsync(
        RefreshToken refreshToken, 
        bool saveChanges = true, 
        CancellationToken cancellationToken = default)
    {
        var validationResult = refreshTokenValidator.Validate(refreshToken);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors.ToString());

        return refreshTokenRepository.CreateAsync(refreshToken, saveChanges, cancellationToken);
    }

    public ValueTask<AccessToken?> GetAccessTokenByIdAsync(
        Guid accessTokenId, 
        CancellationToken cancellationToken = default)
    {
        return accessTokenRepository.GetByIdAsync(accessTokenId, cancellationToken);
    }

    public ValueTask<RefreshToken?> GetRefreshTokenByValueAsync(
        string refreshTokenValue, 
        CancellationToken cancellationToken = default) =>
    refreshTokenRepository.GetByValueAsync(refreshTokenValue, cancellationToken);

    public async ValueTask RevokeAccessTokenAsync(Guid accessTokenId, CancellationToken cancellationToken = default)
    {
        var accessToken = await GetAccessTokenByIdAsync(accessTokenId, cancellationToken);

        if (accessToken is null)
            throw new InvalidOperationException($"Access with id {accessTokenId} not found.");

        accessToken.IsRevoked = true;
        await accessTokenRepository.UpdateAsync(accessToken, cancellationToken);
    }
    
    public async ValueTask RemoveAccessTokenAsync(Guid accessTokenId, CancellationToken cancellationToken = default)
    {
        await accessTokenRepository.DeleteByIdAsync(accessTokenId, cancellationToken);
    }

    public ValueTask RemoveRefreshTokenAsync(
        string refreshTokenValue, 
        CancellationToken cancellationToken = default)
    {
        return refreshTokenRepository.RemoveAsync(refreshTokenValue, cancellationToken);
    }
}