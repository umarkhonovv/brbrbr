using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tasks.Commands;

public class DeleteTaskCommand(int id) : ICommand
{
    public int Id { get; set; } = id;
}
