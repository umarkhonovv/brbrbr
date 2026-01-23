using System.Linq.Expressions;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Identity.Services;

public class UserService(
    IEntityRepositoryBase<User, ApplicationDbContext> repository,
    ApplicationDbContext dbContext) : IUserService
{
    public IQueryable<User?> Get(Expression<Func<User, bool>>? predicate = null)
    {
        var query = dbContext.Users.Include(u => u.Role)
            .Include(u => u.Branch)
            .Include(u => u.Status)
            .Include(u => u.Worker)
            .AsQueryable();

        if (predicate is not null)
            query = query.Where(predicate);

        return query;
    }

    public async Task<User> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await dbContext.Users
            .Where(x => x.Id == id)
            .Include(x => x.Role)
            .Include(x => x.Branch)
            .Include(x => x.Status)
            .Include(x => x.Worker)
            .Include(x => x.CashAccount)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);

        if (result == null)
            throw new KeyNotFoundException($"User with id {id} not found.");

        return result;
    }

    public async Task<User?> CreateAsync(User user, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(user, cancellationToken: cancellationToken);
    }

    public async Task<User> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user), "User cannot be null.");

        return await repository.UpdateAsync(user, cancellationToken: cancellationToken);
    }

    public async Task<User?> DeleteAsync(User user, CancellationToken cancellationToken)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user), "User cannot be null.");

        return await repository.DeleteAsync(user, cancellationToken: cancellationToken);
    }

    public async Task<User?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<User?> SignInByCode(SignInDetails signInDetails, CancellationToken cancellationToken)
    {
        var result = await dbContext.Users
            .Include(x => x.Role)
            .Include(x => x.Branch)
            .Include(x => x.Status)
            .Include(x => x.Worker)
            .Where(x => x.UserName == signInDetails.UserName && x.Password == signInDetails.Password)
            .ToListAsync(cancellationToken: cancellationToken);
        return result.SingleOrDefault();
    }
}