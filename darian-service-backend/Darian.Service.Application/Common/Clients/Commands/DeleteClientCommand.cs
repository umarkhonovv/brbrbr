using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Clients.Commands;

public class DeleteClientCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}