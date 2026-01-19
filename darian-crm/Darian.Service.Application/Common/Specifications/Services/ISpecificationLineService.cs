using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Specifications;
using System.Linq.Expressions;

namespace Darian.Service.Application.Common.Specifications.Services;

public interface ISpecificationLineService
{
    IQueryable<SpecificationLine?> Get(Expression<Func<SpecificationLine, bool>>? predicate, ServicesFilterModel filterModel);

    Task<SpecificationLine?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<SpecificationLine?> CreateAsync(SpecificationLine specificationEntity, CancellationToken cancellationToken);

    Task<SpecificationLine> UpdateAsync(SpecificationLine specificationEntity, CancellationToken cancellationToken);

    Task<SpecificationLine?> DeleteAsync(SpecificationLine specificationEntity, CancellationToken cancellationToken);

    Task<SpecificationLine?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}