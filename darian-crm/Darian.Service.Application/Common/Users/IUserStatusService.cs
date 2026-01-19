using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Application.Common.Users;

public interface IUserStatusService
{
    Task<UserStatus?> GetByIdAsync(int id, CancellationToken cancellationToken);
}