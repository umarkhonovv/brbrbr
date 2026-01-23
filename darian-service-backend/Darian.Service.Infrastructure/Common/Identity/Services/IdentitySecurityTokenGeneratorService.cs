using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Domain.Common.Constants;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Extensions;
using Darian.Service.Domain.Identity;
using Darian.Service.Domain.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Darian.Service.Infrastructure.Common.Identity.Services;

public class IdentitySecurityTokenGeneratorService(IOptions<JwtSettings> jwtSettings) : IIdentitySecurityTokenGeneratorService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;
    private IIdentitySecurityTokenGeneratorService _identitySecurityTokenGeneratorServiceImplementation;

    public AccessToken GenerateAccessToken(User user)
    {
        var accessToken = new AccessToken
        {
            Id = Guid.NewGuid()
        };

        var jwtToken = GetToken(user,accessToken);

        var token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
        accessToken.Token = token;

        return accessToken;
    }
    
    public Guid GetAccessTokenId(string accessToken)
    {
        var tokenValue = accessToken.Split(' ')[1];

        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(tokenValue);

        var tokenId = token.Claims.FirstOrDefault(c => c.Type == ClaimConstants.AccessTokenId)?.Value;

        if (string.IsNullOrEmpty(tokenId))
            throw new ArgumentException("Invalid AccessToken");

        return Guid.Parse(tokenId);
    }

    public JwtSecurityToken GetToken(User user, AccessToken accessToken)
    {
        var claims = GetClaims(user, accessToken);
        
        accessToken.Id = Guid.NewGuid();
        
        accessToken.ExpiryTime = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationTimeInMinutes);
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        return new JwtSecurityToken(
            issuer: _jwtSettings.ValidIssuer,
            audience: _jwtSettings.ValidAudience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: accessToken.ExpiryTime,
            signingCredentials: credentials
        );
    }

    public List<Claim> GetClaims(User employee, AccessToken accessToken)
    {
        return
        [
            new Claim(ClaimTypes.Name, employee.FirstName),
            
            new Claim(ClaimConstants.EmployeeID, employee.Id.ToString()),

            new Claim(ClaimConstants.AccessTokenId, accessToken.Id.ToString()),
            
            new Claim(JwtRegisteredClaimNames.Jti, accessToken.Id.ToString()),
            
            new Claim(ClaimConstants.WorkerId, employee.Worker is not null ? employee.Worker.Id.ToString() : "-1"),
        ];
    }

    public RefreshToken GenerateRefreshToken(User employee, bool extendedExpiryTime = false)
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);

        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = Convert.ToBase64String(randomNumber),
            ExpiryTime = DateTime.UtcNow.AddMinutes(
                extendedExpiryTime
                    ? _jwtSettings.RefreshTokenExtendedExpirationTimeInMinutes
                    : _jwtSettings.RefreshTokenExpirationTimeInMinutes
            )
        };
    }

    public (AccessToken AccessToken, bool IsExpired)? GetAccessToken(string tokenValue)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var getAccessToken = () =>
        {
            var tokenWithoutPrefix = tokenValue.Replace("Bearer ", string.Empty);
            
            // Remove lifetime validation
            var tokenValidationParameters = _jwtSettings.MapToTokenValidationParameters();
            tokenValidationParameters.ValidateLifetime = false;
            
            var principal = tokenHandler.ValidateToken(tokenWithoutPrefix, tokenValidationParameters, out var validatedToken);
        
            if (validatedToken is not JwtSecurityToken jwtSecurityToken || !jwtSecurityToken.Header.Alg.Equals(
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.InvariantCultureIgnoreCase
                ))
                throw new SecurityTokenException("Invalid token");
            
            var isExpired = jwtSecurityToken.ValidTo.ToUniversalTime() < DateTime.UtcNow;

            return (new AccessToken
            {
                Id = Guid.Parse(principal.FindFirst(JwtRegisteredClaimNames.Jti)!.Value),
                EmployeeCode = principal.FindFirst(ClaimConstants.EmployeeCode)!.Value,
                Token = tokenValue,
                ExpiryTime = jwtSecurityToken.ValidTo.ToUniversalTime()
            }, isExpired);
        };

        return getAccessToken.GetValue().Data;
    }
}