using Darian.Service.Domain.Enums;
using Darian.Service.Domain.Identity;
using Darian.Service.Domain.Settings;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Darian.Service.Infrastructure.Validators;

public class RefreshTokenValidator : AbstractValidator<RefreshToken>
{
    public RefreshTokenValidator(IOptions<JwtSettings> jwtSettings)
    {
        var identityTokenSettingsValue = jwtSettings.Value;

        RuleSet(
            nameof(EEntityEvent.OnCreate),
            () =>
            {
                RuleFor(refreshToken => refreshToken.Id).NotEqual(Guid.Empty);

                RuleFor(refreshToken => refreshToken.Token).NotEmpty();

                RuleFor(refreshToken => refreshToken.ExpiryTime)
                    .GreaterThan(DateTime.UtcNow)
                    .Custom((refreshToken, context) =>
                        {
                            if (refreshToken >
                                DateTimeOffset.UtcNow.AddMinutes(identityTokenSettingsValue.RefreshTokenExtendedExpirationTimeInMinutes))
                                context.AddFailure(
                                    nameof(RefreshToken.ExpiryTime),
                                    $"{nameof(RefreshToken.ExpiryTime)} cannot be greater than the expiration time of the JWT token."
                                );
                        }
                    )
                    .When(refreshToken => refreshToken.EnableExtendedExpiryTime)
                    .Custom((refreshToken, context) =>
                        {
                            if (refreshToken > DateTimeOffset.UtcNow.AddMinutes(identityTokenSettingsValue.RefreshTokenExpirationTimeInMinutes))
                                context.AddFailure(
                                    nameof(RefreshToken.ExpiryTime),
                                    $"{nameof(RefreshToken.ExpiryTime)} cannot be greater than the expiration time of the JWT token."
                                );
                        }
                    )
                    .When(refreshToken => !refreshToken.EnableExtendedExpiryTime);
            }
        );
    }
}