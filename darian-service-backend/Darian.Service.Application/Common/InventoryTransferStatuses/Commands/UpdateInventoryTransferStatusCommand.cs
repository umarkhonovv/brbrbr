using Darian.Service.Application.DTOs.InventoryTransferStatuses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;

namespace Darian.Service.Application.Common.InventoryTransferStatuses.Commands;

public class UpdateInventoryTransferStatusCommand(InventoryTransferStatusUpdateDto updateDto) : ICommand<InventoryTransferStatus>
{
    public InventoryTransferStatusUpdateDto UpdateDto { get; set; } = updateDto;
}