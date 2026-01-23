using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Items;
using Microsoft.AspNetCore.Http;

namespace Darian.Service.Application.Common.Items.Service;

public interface IItemsService
{
    IQueryable<Item> Get(Expression<Func<Item, bool>>? predicate = null);

    Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Item?> CreateAsync(Item item, CancellationToken cancellationToken = default);

    Task<bool> CreateRangeAsync(IEnumerable<Item> items, CancellationToken cancellationToken = default);

    Task<Item?> UpdateAsync(Item item, CancellationToken cancellationToken = default);

    Task<Item?> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ImportItemsFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default);

    Task CreateDefaultBrandModels(CancellationToken cancellationToken = default);
}