using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Application.Common.Items.Service;

public interface IItemBrandsService
{
    IQueryable<ItemBrand?> GetBrands(Expression<Func<ItemBrand, bool>>? predicate = null);

    Task<ItemBrand?> GetBrandByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ItemBrand?> CreateBrandAsync(ItemBrand brand, CancellationToken cancellationToken = default);

    Task<ItemBrand?> UpdateBrandAsync(ItemBrand brand, CancellationToken cancellationToken = default);

    Task<ItemBrand?> DeleteBrandByIdAsync(int id, CancellationToken cancellationToken = default);
}