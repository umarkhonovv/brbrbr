using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.InventoryTransfers.Commands;

public class CreateInventoryTransferCommand(InventoryTransferCreateDto inventoryTransferCreateDto) : ICommand<InventoryTransferGetDto>
{
    public InventoryTransferCreateDto InventoryTransferCreateDto { get; set; } = inventoryTransferCreateDto;
}