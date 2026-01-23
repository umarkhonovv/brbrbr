using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Workers.Commands;

public class DeleteWorkerCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}