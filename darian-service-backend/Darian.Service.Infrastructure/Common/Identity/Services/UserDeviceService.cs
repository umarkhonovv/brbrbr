using System.Linq.Expressions;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Identity.Services;

public class UserDeviceService(IEntityRepositoryBase<UserDevice, ApplicationDbContext> userDeviceRepository) : IUserDeviceService
{
    public IQueryable<UserDevice?> GetUserDevices(Expression<Func<UserDevice, bool>>? predicate = null)
    {
        return userDeviceRepository.Get(predicate);
    }

    public async Task<UserDevice?> CreateAsync(UserDevice userDevice, CancellationToken cancellationToken)
    {
        return await userDeviceRepository.CreateAsync(userDevice, cancellationToken: cancellationToken);
    }

    public async Task<UserDevice?> UpdateAsync(UserDevice userDevice, CancellationToken cancellationToken)
    {
        return await userDeviceRepository.UpdateAsync(userDevice, cancellationToken: cancellationToken);
    }
}