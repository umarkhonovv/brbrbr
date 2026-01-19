using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Application.Common.Users;

public interface IUserRolesService
{
    IQueryable<UserRole?> Get(Expression<Func<UserRole, bool>> predicate);
    
    Task<UserRole?> GetByIdAsync(int id, CancellationToken cancellationToken);
}