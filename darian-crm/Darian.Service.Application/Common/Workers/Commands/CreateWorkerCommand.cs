using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Application.Common.Workers.Commands;

public class CreateWorkerCommand(WorkerCreateDto workerCreateDto) : ICommand<Worker>
{
    public WorkerCreateDto WorkerCreateDto { get; set; } = workerCreateDto;
}