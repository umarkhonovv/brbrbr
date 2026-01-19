using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Workers.Commands;

public class UpdateWorkerCommand(WorkerUpdateDto workerUpdateDto) : ICommand<bool>
{
    public WorkerUpdateDto WorkerUpdateDto { get; set; } = workerUpdateDto;
}