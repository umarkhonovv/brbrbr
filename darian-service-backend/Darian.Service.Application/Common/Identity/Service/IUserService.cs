using System.Linq.Expressions;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Identity;

namespace Darian.Service.Application.Common.Identity.Service;

public interface IUserService
{
    IQueryable<User?> Get(Expression<Func<User, bool>>? predicate = null);
    
    Task<User> GetById(int id, CancellationToken cancellationToken);
    
    Task<User?> CreateAsync(User user, CancellationToken cancellationToken);
    
    Task<User> UpdateAsync(User user, CancellationToken cancellationToken);
    
    Task<User?> DeleteAsync(User user, CancellationToken cancellationToken);
    
    Task<User?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<User?> SignInByCode(SignInDetails signInDetails, CancellationToken cancellationToken);
    
}