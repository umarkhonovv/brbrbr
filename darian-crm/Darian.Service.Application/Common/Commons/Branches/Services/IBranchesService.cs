using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Commons;

namespace Darian.Service.Application.Common.Commons.Branches.Services;

public interface IBranchesService
{
    IQueryable<Branch?> GetAsync(Expression<Func<Branch, bool>>? predicate);
    
    Task<Branch?> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<Branch?> CreateAsync(Branch branch, CancellationToken cancellationToken);
    
    Task<Branch> UpdateAsync(Branch branch, CancellationToken cancellationToken);
    
    Task<Branch?> DeleteAsync(Branch branch, CancellationToken cancellationToken);
    
    Task<Branch?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}