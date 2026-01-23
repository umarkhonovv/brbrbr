using Darian.Service.Application.Common.InventoryTransfers.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.InventoryTransfers.CommandHandlers;

public class DeleteInventoryTransferCommandHandler(ApplicationDbContext context) : ICommandHandler<DeleteInventoryTransferCommand, bool>
{
    public async Task<bool> Handle(DeleteInventoryTransferCommand request, CancellationToken cancellationToken)
    {
        Domain.Entities.InventoryTransfers.InventoryTransfer? transfer = await context.InventoryTransfers
            .Include(entity => entity.Status)
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException($"Inventory transfer is not exists with ID {request.Id}.");

        if (transfer.Status.Name.ToLower() != "new")
            throw new InvalidOperationException("Deletion is only allowed for entities with the status 'NEW'.");

        await context.Database.BeginTransactionAsync(cancellationToken);

        context.Remove(transfer);
        await context.InventoryTransferLines
            .Where(entity => entity.InventoryTransferId == transfer.Id)
            .ExecuteDeleteAsync(cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        await context.Database.CommitTransactionAsync(cancellationToken);

        return true;
    }
}