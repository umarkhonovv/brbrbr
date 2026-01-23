using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.InventoryTransfers.Commands;

public class DeleteInventoryTransferCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}