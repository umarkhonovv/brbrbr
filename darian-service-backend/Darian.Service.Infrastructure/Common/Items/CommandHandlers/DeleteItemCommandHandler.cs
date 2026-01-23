using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Items.CommandHandlers;

public class DeleteItemCommandHandler(ApplicationDbContext dbContext) : ICommandHandler<DeleteItemCommand, bool>
{
    public async Task<bool> Handle(DeleteItemCommand request, CancellationToken cancellationToken)
    {
        var item = await dbContext.Items
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken)
            ?? throw new ArgumentNullException($"Item is not exists with ID '{request.Id}'.");

        var hasConnection = await dbContext.Items
            .Where(entity => entity.Id == item.Id)
            .AnyAsync(entity => entity.UsageItems.Count > 0 || entity.ItemWarehouses.Count > 0
                || entity.WriteOffs.Count > 0 || entity.PurchaseDocumentLines.Count > 0
                || entity.Installments.Count > 0 || entity.ClientRequests.Count > 0 || entity.InvoiceLines.Count > 0);

        var hasConnectionWithSpecification = await dbContext.Specifications
            .AnyAsync(entity => entity.ItemId == item.Id, cancellationToken);

        var hasConnectionWithSpecificationLine = await dbContext.Specifications
            .AnyAsync(entity => entity.ItemId == item.Id, cancellationToken);

        if (hasConnection || hasConnectionWithSpecification || hasConnectionWithSpecificationLine)
            throw new InvalidOperationException($"Item has relation with other tables with ID '{item.Id}'.");

        dbContext.Remove(item);
        dbContext.SaveChanges();

        return true;
    }
}