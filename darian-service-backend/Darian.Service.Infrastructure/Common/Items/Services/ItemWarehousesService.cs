using System.Linq.Expressions;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Items.Services;

public class ItemWarehousesService(IEntityRepositoryBase<ItemWarehouse, ApplicationDbContext> repository, ApplicationDbContext dbContext)
    : IItemWarehousesService
{
    public IQueryable<ItemWarehouse> Get(Expression<Func<ItemWarehouse, bool>>? predicate = null)
    {
        return dbContext.ItemWarehouses
            .Include(x => x.Item)
            .ThenInclude(x => x.Group)
            .Include(x => x.Item)
            .ThenInclude(x => x.Brand)
            .Include(x => x.BinLocation)
            .Include(x => x.Warehouse)
            .Include(x => x.BinLocationCell)
            .Where(predicate ?? (x => true));
    }

    public async Task<ItemWarehouse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<ItemWarehouse?> CreateAsync(ItemWarehouse itemWarehouse, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(itemWarehouse, cancellationToken: cancellationToken);
    }

    public async Task<ItemWarehouse?> UpdateAsync(ItemWarehouse itemWarehouse, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(itemWarehouse, cancellationToken: cancellationToken);
    }

    public async Task<ItemWarehouse?> DeleteAsync(ItemWarehouse itemWarehouse, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(itemWarehouse, cancellationToken: cancellationToken);
    }

    public async Task<ItemWarehouse?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
    }

    public Task<bool> AddOrUpdateItemWarehouseFromPurchaseInvoiceAsync(IEnumerable<ItemWarehouse> itemWarehouses, CancellationToken cancellationToken = default)
    {

        foreach (var itemWarehouse in itemWarehouses)
        {
            var existingItemWarehouse = dbContext.ItemWarehouses
                .FirstOrDefault(x => x.ItemId == itemWarehouse.ItemId && x.WarehouseId == itemWarehouse.WarehouseId && x.BinLocationId == itemWarehouse.BinLocationId  && x.BinLocationCellId == itemWarehouse.BinLocationCellId);

            if (existingItemWarehouse != null)
            {
                existingItemWarehouse.OnHand += itemWarehouse.OnHand;
                dbContext.ItemWarehouses.Update(existingItemWarehouse);
            }
            else
                dbContext.ItemWarehouses.Add(itemWarehouse);
            
        }

        return dbContext.SaveChangesAsync(cancellationToken).ContinueWith(t => t.Result > 0, cancellationToken);
    }
}