using Darian.Service.Application.Common.InventoryTransferStatuses.Commands;
using Darian.Service.Application.Common.InventoryTransferStatuses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.InventoryTransferStatuses.CommandHandlers;

public class DeleteInventoryTransferStatusCommandHandler(IInventoryTransferStatusService service, ApplicationDbContext context)
    : ICommandHandler<DeleteInventoryTransferStatusCommand, bool>
{
    public async Task<bool> Handle(DeleteInventoryTransferStatusCommand request, CancellationToken cancellationToken)
    {
        if (await context.InventoryTransfers.AnyAsync(entity => entity.StatusId == request.Id))
            throw new InvalidOperationException($"An inventory request is exists in this status with ID {request.Id}.");

        var result = await service.DeleteByIdAsync(request.Id, cancellationToken);

        return result is not null ? true : false;
    }
}