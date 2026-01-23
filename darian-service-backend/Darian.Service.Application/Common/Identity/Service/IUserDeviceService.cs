using System.Linq.Expressions;
using Darian.Service.Domain.Identity;

namespace Darian.Service.Application.Common.Identity.Service;

public interface IUserDeviceService
{
    IQueryable<UserDevice?> GetUserDevices(Expression<Func<UserDevice, bool>>? predicate = null);

    Task<UserDevice?> CreateAsync(UserDevice userDevice, CancellationToken cancellationToken);
    
    Task<UserDevice?> UpdateAsync(UserDevice userDevice, CancellationToken cancellationToken);
}