using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Application.Common.Items.Service;

public interface IItemWarehousesService
{
    IQueryable<ItemWarehouse> Get(Expression<Func<ItemWarehouse, bool>>? predicate = null);

    Task<ItemWarehouse?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ItemWarehouse?> CreateAsync(ItemWarehouse itemWarehouse, CancellationToken cancellationToken);

    Task<ItemWarehouse?> UpdateAsync(ItemWarehouse itemWarehouse, CancellationToken cancellationToken);

    Task<ItemWarehouse?> DeleteAsync(ItemWarehouse itemWarehouse, CancellationToken cancellationToken);

    Task<ItemWarehouse?> DeleteByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> AddOrUpdateItemWarehouseFromPurchaseInvoiceAsync(IEnumerable<ItemWarehouse> itemWarehouses,
        CancellationToken cancellationToken = default);
}