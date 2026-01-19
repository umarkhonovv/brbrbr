using System.Linq.Expressions;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Branches.Service;

public class BranchesService(IEntityRepositoryBase<Branch, ApplicationDbContext> repository, ApplicationDbContext applicationDbContext)
    : IBranchesService
{
    public IQueryable<Branch?> GetAsync(Expression<Func<Branch, bool>>? predicate)
    {
        var query = applicationDbContext.Branches.Include(x => x.Region).Where(predicate ?? (b => true));
        return query;
    }

    public async Task<Branch?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, asNoTracking: false, cancellationToken);
    }

    public async Task<Branch?> CreateAsync(Branch branch, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(branch, saveChanges: true, cancellationToken);
    }

    public async Task<Branch> UpdateAsync(Branch branch, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(branch, saveChanges: true, cancellationToken);
    }

    public async Task<Branch?> DeleteAsync(Branch branch, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(branch, saveChanges: true, cancellationToken);
    }

    public async Task<Branch?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, saveChanges: true, cancellationToken);
    }
}