using System.Linq.Expressions;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Services;

namespace Darian.Service.Application.Common.Services.Service;

public interface IServicesService
{
    IQueryable<ServiceEntity?> Get(Expression<Func<ServiceEntity, bool>>? predicate, ServicesFilterModel filterModel);
    
    Task<ServiceEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<ServiceEntity?> CreateAsync(ServiceEntity serviceEntity, CancellationToken cancellationToken);
    
    Task<ServiceEntity> UpdateAsync(ServiceEntity serviceEntity, CancellationToken cancellationToken);
    
    Task<ServiceEntity?> DeleteAsync(ServiceEntity serviceEntity, CancellationToken cancellationToken);
    
    Task<ServiceEntity?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}