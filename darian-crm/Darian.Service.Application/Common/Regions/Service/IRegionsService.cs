using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Commons;

namespace Darian.Service.Application.Common.Regions.Service;

public interface IRegionsService
{
    IQueryable<Region?> GetAsync(Expression<Func<Region, bool>>? predicate);
    
    IQueryable<District> GetDistricts(Expression<Func<District, bool>>? predicate);
    
    Task<District?> GetDistrictByIdAsync(int id, CancellationToken cancellationToken);
    
    IQueryable<Quarter> GetQuarters(Expression<Func<Quarter, bool>>? predicate);
    
    IQueryable<Village> GetVillages(Expression<Func<Village, bool>>? predicate);
    
    Task<Village?> GetVillageByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<Region?> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<Region?> CreateAsync(Region region, CancellationToken cancellationToken);
    
    Task<Region> UpdateAsync(Region region, CancellationToken cancellationToken);
    
    Task<Region?> DeleteAsync(Region region, CancellationToken cancellationToken);
    
    Task<Region?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}