using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.InventoryTransfers.Commands;

public class UpdateInventoryTransferStatusCommand(InventoryTransferRequestStatusUpdateDto updateDto) : ICommand<InventoryTransferGetDto>
{
    public InventoryTransferRequestStatusUpdateDto UpdateDto { get; set; } = updateDto;
}