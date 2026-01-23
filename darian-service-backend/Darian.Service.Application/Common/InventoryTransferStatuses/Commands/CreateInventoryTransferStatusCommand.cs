using Darian.Service.Application.DTOs.InventoryTransferStatuses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.InventoryTransfers;

namespace Darian.Service.Application.Common.InventoryTransferStatuses.Commands;

public class CreateInventoryTransferStatusCommand(InventoryTransferStatusCreateDto createDto) : ICommand<InventoryTransferStatus>
{
    public InventoryTransferStatusCreateDto CreateDto { get; set; } = createDto;
}