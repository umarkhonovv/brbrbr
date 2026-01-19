using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Suppliers.Commands;

public class DeleteSupplierCommand(int id) : ICommand
{
    public int Id { get; set; } = id;
}