using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.Services.Services;

public class ServicesService(IEntityRepositoryBase<ServiceEntity, ApplicationDbContext> repository, ApplicationDbContext applicationDbContext) : IServicesService
{
    public IQueryable<ServiceEntity?> Get(Expression<Func<ServiceEntity, bool>>? predicate, ServicesFilterModel filterModel)
    {
        var query = applicationDbContext.Services
            .Include(x => x.ServiceGroup)
            .Include(x => x.ServiceType)
            .Where(predicate ?? (s => true));

        if (!string.IsNullOrWhiteSpace(filterModel.Keyword))
        {
            var keyword = filterModel.Keyword;
            query = query.Where(s =>
                s.Name.ToLower().Contains(keyword.ToLower()) ||
                s.Code.ToLower().Contains(keyword.ToLower()));
        }

        if (filterModel.ServiceGroupId != 0)
            query = query.Where(s => s.ServiceGroupId == filterModel.ServiceGroupId);

        if (filterModel.ServiceTypeId != 0)
            query = query.Where(s => s.ServiceTypeId == filterModel.ServiceTypeId);

        if (!string.IsNullOrWhiteSpace(filterModel.Name))
            query = query.Where(s => s.Name.ToLower().Contains(filterModel.Name.ToLower()));

        if (!string.IsNullOrWhiteSpace(filterModel.Code))
            query = query.Where(s => s.Code.ToLower().Contains(filterModel.Code.ToLower()));

        if (filterModel.IsCanceled is not null)
            query = query.Where(entity => entity.IsCanceled == filterModel.IsCanceled);

        return query
            .OrderByDescending(s => s.Code)
            .Skip(filterModel.PageSize * filterModel.Skip)
            .Take(filterModel.PageSize);
    }

    public async Task<ServiceEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, asNoTracking: true, cancellationToken);
    }

    public async Task<ServiceEntity?> CreateAsync(ServiceEntity serviceEntity, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(serviceEntity, saveChanges: true, cancellationToken);
    }

    public async Task<ServiceEntity> UpdateAsync(ServiceEntity serviceEntity, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(serviceEntity, saveChanges: true, cancellationToken);
    }

    public async Task<ServiceEntity?> DeleteAsync(ServiceEntity serviceEntity, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(serviceEntity, saveChanges: true, cancellationToken);
    }

    public async Task<ServiceEntity?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, saveChanges: true, cancellationToken);
    }
}