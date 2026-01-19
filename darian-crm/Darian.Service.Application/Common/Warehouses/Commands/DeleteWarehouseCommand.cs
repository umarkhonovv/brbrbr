using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Warehouses.Commands;

public class DeleteWarehouseCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}