using Darian.Service.Application.Common.Users;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Users.Services;

public class UserStatusService(IEntityRepositoryBase<UserStatus, ApplicationDbContext> repository) : IUserStatusService
{
    public async Task<UserStatus?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }
}