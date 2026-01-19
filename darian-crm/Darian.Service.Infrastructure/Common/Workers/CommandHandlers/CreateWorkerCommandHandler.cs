using AutoMapper;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.Common.Workers.Commands;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Workers;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Darian.Service.Infrastructure.Common.Workers.CommandHandlers;

public partial class CreateWorkerCommandHandler(
    IWorkersService workersService,
    IBranchesService branchesService,
    IWorkerGroupsService workerGroupsService,
    IMapper mapper) : ICommandHandler<CreateWorkerCommand, Worker>
{
    public async Task<Worker> Handle(CreateWorkerCommand request, CancellationToken cancellationToken)
    {
        var worker = mapper.Map<Worker>(request.WorkerCreateDto);

        var branch = await branchesService.GetByIdAsync(worker.BranchId, cancellationToken);
        if (branch is null)
            throw new ArgumentException($"Branch with ID {worker.BranchId} does not exist.");


        var group = await workerGroupsService.GetByIdAsync(worker.GroupId, cancellationToken);

        if (group is null)
            throw new ArgumentException($"Group with ID {worker.GroupId} does not exist.");

        worker.CreatedTime = DateTime.UtcNow.AddHours(5);
        worker.Code = await GenerateNextCodeAsync();
        worker.Id = await workersService.Get(null).MaxAsync(entity => entity.Id) + 1;

        var result = await workersService.CreateAsync(worker, cancellationToken);

        if (result is null)
            throw new InvalidOperationException("Failed to create worker.");

        return result;
    }


    private async Task<string> GenerateNextCodeAsync()
    {
        var lastCard = await workersService.Get(null)
            .OrderByDescending(c => c!.Code)
            .Select(c => c!.Code)
            .FirstOrDefaultAsync();

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
        {
            nextNumber = int.Parse(lastCard.Substring(2)) + 1;
        }

        return $"W-{nextNumber:D4}";
    }

    [GeneratedRegex(@"^W-\d{4}$")]
    private static partial Regex MyRegex();
}