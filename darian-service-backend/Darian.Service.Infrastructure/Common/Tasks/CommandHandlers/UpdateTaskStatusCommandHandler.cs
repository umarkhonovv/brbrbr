using AutoMapper;
using Darian.Service.Application.Common.Tasks.Commands;
using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tasks.CommandHandlers;

internal class UpdateTaskStatusCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<UpdateTaskStatusCommand, TaskGetDto>
{
    public async Task<TaskGetDto> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await dbContext.Tasks
            .Include(entity => entity.AssignedTo).ThenInclude(entity => entity.Role)
            .Include(entity => entity.CreatedBy).ThenInclude(entity => entity!.Role)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id, cancellationToken)
            ?? throw new ArgumentNullException($"Task is not found with ID '{request.Dto.Id}'.");

        if (task.Status == request.Dto.Status)
            return mapper.Map<TaskGetDto>(task);

        if (task.IsCanceled)
            throw new InvalidOperationException($"Task is canceled. It is not allow to change it.");

        if (task.Status == EDocStatus.Close)
            throw new InvalidOperationException(
                $"Current task status is {task.Status.ToString()}. It is not allow to change the status to {request.Dto.Status.ToString()}."
                );

        if (!task.IsCompleted)
            throw new InvalidOperationException($"Task is not completed with ID '{task.Id}'.");

        task.Status = request.Dto.Status;
        task.ClosedAt = DateTimeOffset.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<TaskGetDto>(task);
    }
}
