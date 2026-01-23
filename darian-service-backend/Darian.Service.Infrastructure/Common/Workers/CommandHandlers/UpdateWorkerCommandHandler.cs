using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.Common.Workers.Commands;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Infrastructure.Common.Workers.CommandHandlers;

public class UpdateWorkerCommandHandler(IWorkersService workersService, IWorkerGroupsService workerGroupsService, IBranchesService branchesService)
    : ICommandHandler<UpdateWorkerCommand, bool>
{
    public async Task<bool> Handle(UpdateWorkerCommand request, CancellationToken cancellationToken)
    {
        var workerUpdateDto = request.WorkerUpdateDto;

        var branch = branchesService.GetByIdAsync(workerUpdateDto.BranchId, cancellationToken).Result;
        if (branch is null)
            throw new ArgumentException($"Branch with ID {workerUpdateDto.BranchId} does not exist.");

        var group = workerGroupsService.GetByIdAsync(workerUpdateDto.GroupId, cancellationToken).Result;
        if (group is null)
            throw new ArgumentException($"Group with ID {workerUpdateDto.GroupId} does not exist.");


        var worker = workersService.GetByIdAsync(workerUpdateDto.Id, cancellationToken).Result;

        if (worker is null)
            throw new ArgumentException($"Worker with ID {workerUpdateDto.Id} does not exist.");

        worker.Name = workerUpdateDto.Name;
        worker.PhoneNumber = workerUpdateDto.PhoneNumber;
        worker.GroupId = workerUpdateDto.GroupId;
        worker.BranchId = workerUpdateDto.BranchId;
        worker.Region = workerUpdateDto.Region;
        worker.Status = workerUpdateDto.Status;

        worker.ModifiedTime = DateTime.UtcNow.AddHours(5);

        var result = await workersService.UpdateAsync(worker, cancellationToken);

        if (result is null)
            throw new InvalidOperationException("Failed to update worker.");

        return true;
    }
}