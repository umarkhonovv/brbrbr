using Darian.Service.Application.Common.InventoryTransferStatuses.Commands;
using Darian.Service.Application.Common.InventoryTransferStatuses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Persistence.DataContexts;

namespace Darian.Service.Infrastructure.Common.InventoryTransferStatuses.CommandHandlers;

public class UpdateInventoryTransferStatusCommandHandler(IInventoryTransferStatusService service, ApplicationDbContext context)
    : ICommandHandler<UpdateInventoryTransferStatusCommand, InventoryTransferStatus>
{
    public async Task<InventoryTransferStatus> Handle(UpdateInventoryTransferStatusCommand request, CancellationToken cancellationToken)
    {
        var status = await service.GetByIdAsync(request.UpdateDto.Id, cancellationToken)
                     ?? throw new InvalidOperationException($"Inventory transfer status is not found with ID {request.UpdateDto.Id}.");

        status.Name = request.UpdateDto.Name;

        return await service.UpdateAsync(status, cancellationToken);
    }
}