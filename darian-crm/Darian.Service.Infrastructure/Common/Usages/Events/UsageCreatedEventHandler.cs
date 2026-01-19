using Darian.Service.Application.Common.Usages.Events;
using Darian.Service.Domain.Common.Events;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Darian.Service.Infrastructure.Common.Usages.Events;

public class UsageCreatedEventHandler(IServiceScopeFactory scopeFactory) : IEventHandler<UsageCreatedEvent>
{
    public async Task Handle(UsageCreatedEvent notification, CancellationToken cancellationToken)
    {
        
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        foreach (var item in notification.UsageItems)
        {
            var itemWhs = dbContext.ItemWarehouses
                .Include(x => x.Item)
                .Include(x => x.Warehouse)
                .FirstOrDefault(x => x.ItemId == item.ItemId && x.WarehouseId == item.WarehouseId);
            
            if (itemWhs == null)
                throw new Exception("Item warehouse not found for item id: " + item.ItemId + " and warehouse id: " + item.WarehouseId);
            
            itemWhs.OnHand -= item.Quantity;
            dbContext.ItemWarehouses.Update(itemWhs);
        }
        
        //update item warehouse
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}