using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.InventoryTransferStatuses.Commands;

public class DeleteInventoryTransferStatusCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}