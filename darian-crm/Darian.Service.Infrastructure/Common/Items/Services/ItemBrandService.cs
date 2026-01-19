using System.Linq.Expressions;
using Darian.Service.Application.Common.Items;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Items.Services;

public class ItemBrandService(IEntityRepositoryBase<ItemBrand, ApplicationDbContext> repository) : IItemBrandsService
{
    public IQueryable<ItemBrand?> GetBrands(Expression<Func<ItemBrand, bool>>? predicate = null)
    {
        return repository.Get(predicate);
    }

    public async Task<ItemBrand?> GetBrandByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<ItemBrand?> CreateBrandAsync(ItemBrand brand, CancellationToken cancellationToken = default)
    {
        return await repository.CreateAsync(brand, cancellationToken: cancellationToken);
    }

    public async Task<ItemBrand?> UpdateBrandAsync(ItemBrand brand, CancellationToken cancellationToken = default)
    {
        return await repository.UpdateAsync(brand, cancellationToken: cancellationToken);
    }

    public async Task<ItemBrand?> DeleteBrandByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
    }
}