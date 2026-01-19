using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.CommandHandlers;

internal class DeleteWarehouseCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<DeleteWarehouseCommand, bool>
{
    public async Task<bool> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await dbContext.Warehouses.FirstOrDefaultAsync(entity => entity.Id == request.Id)
            ?? throw new ArgumentNullException($"Warehouse does not exists with ID '{request.Id}'.");

        var hasRelations = await dbContext.Warehouses
            .Where(entity => entity.Id == request.Id)
            .Where(entity => entity.PurchaseDocumentLines.Any()
                || entity.WriteOffs.Any()
                || entity.ItemWarehouses.Any()
                || entity.BinLocations.Any()
                || entity.UsageItems.Any())
            .AnyAsync();

        if (hasRelations)
            throw new InvalidOperationException("Warehouse has related entities and cannot be deleted.");

        dbContext.Remove(warehouse);
        dbContext.SaveChanges();
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}