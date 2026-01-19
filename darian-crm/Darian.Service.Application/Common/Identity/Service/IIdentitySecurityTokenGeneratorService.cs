using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Identity;

namespace Darian.Service.Application.Common.Identity.Service;

public interface IIdentitySecurityTokenGeneratorService
{
    AccessToken GenerateAccessToken(User user);

    RefreshToken GenerateRefreshToken(User user, bool extendedExpiryTime = false);

    (AccessToken AccessToken, bool IsExpired)? GetAccessToken(string tokenValue);

    Guid GetAccessTokenId(string accessToken);

    JwtSecurityToken GetToken(User user, AccessToken accessToken);

    List<Claim> GetClaims(User employee, AccessToken accessToken);
}
