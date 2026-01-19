using Darian.Service.Application.Common.InventoryTransferStatuses.Commands;
using Darian.Service.Application.Common.InventoryTransferStatuses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;

namespace Darian.Service.Infrastructure.Common.InventoryTransferStatuses.CommandHandlers;

public class CreateInventoryTransferStatusCommandHandler(IInventoryTransferStatusService service) : ICommandHandler<CreateInventoryTransferStatusCommand, InventoryTransferStatus>
{
    public async Task<InventoryTransferStatus> Handle(CreateInventoryTransferStatusCommand request, CancellationToken cancellationToken)
    {
        var status = new InventoryTransferStatus
        {
            Name = request.CreateDto.Name,
        };

        await service.CreateAsync(status, cancellationToken);

        return status;
    }
}