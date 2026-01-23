using System.Linq.Expressions;
using Darian.Service.Application.Common.Users;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Users.Services;

public class UserRolesService(IEntityRepositoryBase<UserRole, ApplicationDbContext> repository) : IUserRolesService
{
    public IQueryable<UserRole?> Get(Expression<Func<UserRole, bool>>? predicate = null)
    {
        return repository.Get(predicate);
    }

    public async Task<UserRole?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }
}