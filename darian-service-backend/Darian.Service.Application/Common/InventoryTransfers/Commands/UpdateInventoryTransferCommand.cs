using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;

namespace Darian.Service.Application.Common.InventoryTransfers.Commands;

public class UpdateInventoryTransferCommand(InventoryTransferUpdateDto inventoryTransferUpdateDto) : ICommand<InventoryTransferGetDto>
{
    public InventoryTransferUpdateDto UpdateDto { get; set; } = inventoryTransferUpdateDto;
}