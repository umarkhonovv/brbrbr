using Darian.Service.Application.Common.Usages.Commands;
using Darian.Service.Application.Common.Usages.Events;
using Darian.Service.Application.EventBus.Brokers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Usages;
using Darian.Service.Infrastructure.Helpers;
using Darian.Service.Persistence.DataContexts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Usages.CommandHandlers;

public class CreateUsageCommandHandler(ApplicationDbContext dbContext, IEventBusBroker eventBusBroker) : ICommandHandler<CreateUsageCommand, Usage>
{
    public async Task<Usage> Handle(CreateUsageCommand request, CancellationToken cancellationToken)
    {
        
        var usageDto = request.UsageCreateDto;
        var usageItems = usageDto.UsageItems.Select(x => new UsageItem()
        {
            ItemId = x.ItemId,
            Quantity = x.Quantity,
            WarehouseId = x.WarehouseId
        }).ToList();
        
        await eventBusBroker.PublishLocalAsync(new UsageCreatedEvent(usageItems), cancellationToken);

        var userId = HttpContextHelper.EmployeeId;

        var usage = new Usage
        {
            CreatedTime = DateTimeOffset.UtcNow.AddHours(5),
            CreatedByUserId = userId,
            DocDate = DateOnly.FromDateTime(DateTime.Today),
            ClientRequestId = request.UsageCreateDto.ClientRequestId,
            UsageItems = usageItems
        };
        
        
        var createdUsage = await dbContext.AddAsync(usage, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);


        return createdUsage.Entity;
    }
}