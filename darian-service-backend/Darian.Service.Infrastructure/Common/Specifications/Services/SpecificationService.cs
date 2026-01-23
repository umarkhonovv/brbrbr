using System.Linq.Expressions;
using Darian.Service.Application.Common.Specifications.Services;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Specifications.Services;

public class SpecificationService(IEntityRepositoryBase<Specification, ApplicationDbContext> repository) : ISpecificationService
{
    public IQueryable<Specification?> Get(Expression<Func<Specification, bool>>? predicate, ServicesFilterModel filterModel)
    {
        return repository.Get(predicate ?? (entity => true));
    }

    public Task<Specification?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public Task<Specification?> CreateAsync(Specification specificationEntity, CancellationToken cancellationToken)
    {
        return repository.CreateAsync(specificationEntity, true, cancellationToken);
    }

    public Task<Specification> UpdateAsync(Specification specificationEntity, CancellationToken cancellationToken)
    {
        return repository.UpdateAsync(specificationEntity, true, cancellationToken);
    }

    public Task<Specification?> DeleteAsync(Specification specificationEntity, CancellationToken cancellationToken)
    {
        return repository.DeleteAsync(specificationEntity, true, cancellationToken);
    }

    public Task<Specification?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return repository.DeleteByIdAsync(id, true, cancellationToken);
    }
}