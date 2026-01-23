using System.Linq.Expressions;
using Darian.Service.Application.Common.Regions.Service;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Regions.Service;

public class RegionsService(IEntityRepositoryBase<Region, ApplicationDbContext> repository, ApplicationDbContext applicationDbContext) : IRegionsService
{
    public IQueryable<Region?> GetAsync(Expression<Func<Region, bool>>? predicate)
    {
        var query = repository.Get(predicate, asNoTracking: true);
        return query;
    }

    public IQueryable<District> GetDistricts(Expression<Func<District, bool>>? predicate)
    {
        var query = applicationDbContext.Districts.Where(predicate ?? (d => true));
        return query;
    }

    public Task<District?> GetDistrictByIdAsync(int id, CancellationToken cancellationToken)
    {
        return applicationDbContext.Districts
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public IQueryable<Quarter> GetQuarters(Expression<Func<Quarter, bool>>? predicate)
    {
        var query = applicationDbContext.Quarters.Where(predicate ?? (d => true));
        return query;    }

    public IQueryable<Village> GetVillages(Expression<Func<Village, bool>>? predicate)
    {
        var query = applicationDbContext.Villages.Where(predicate ?? (d => true));
        return query;
    }

    public Task<Village?> GetVillageByIdAsync(int id, CancellationToken cancellationToken)
    {
        return applicationDbContext.Villages
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<Region?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, asNoTracking: true, cancellationToken);
    }

    public async Task<Region?> CreateAsync(Region region, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(region, saveChanges: true, cancellationToken);
    }

    public async Task<Region> UpdateAsync(Region region, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(region, saveChanges: true, cancellationToken);
    }

    public async Task<Region?> DeleteAsync(Region region, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync( region, saveChanges: true, cancellationToken);
    }

    public async Task<Region?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, saveChanges: true, cancellationToken);
    }
}