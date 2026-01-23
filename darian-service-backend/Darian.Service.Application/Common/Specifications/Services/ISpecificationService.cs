using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Specifications;
using System.Linq.Expressions;

namespace Darian.Service.Application.Common.Specifications.Services;

public interface ISpecificationService
{
    IQueryable<Specification?> Get(Expression<Func<Specification, bool>>? predicate, ServicesFilterModel filterModel);

    Task<Specification?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Specification?> CreateAsync(Specification specificationEntity, CancellationToken cancellationToken);

    Task<Specification> UpdateAsync(Specification specificationEntity, CancellationToken cancellationToken);

    Task<Specification?> DeleteAsync(Specification specificationEntity, CancellationToken cancellationToken);

    Task<Specification?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}