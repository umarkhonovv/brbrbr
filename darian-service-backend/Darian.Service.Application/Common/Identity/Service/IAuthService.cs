using Darian.Service.Application.Models;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Identity;

namespace Darian.Service.Application.Common.Identity.Service;

public interface IAuthService
{
    ValueTask<Tokens?> SignInByCodeAsync(SignInDetails signInDetails, CancellationToken cancellationToken = default);

    ValueTask<User?> GetByEmployeeId(int employeeCode, CancellationToken cancellationToken);
}
