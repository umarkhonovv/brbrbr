using AutoMapper;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Common.Tasks.Commands;
using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tasks.CommandHandlers;

internal class UpdateTaskCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper,
    IPushNotificationService notificationService
    ) : ICommandHandler<UpdateTaskCommand, TaskGetDto>
{
    public async Task<TaskGetDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await dbContext.Tasks
            .Include(entity => entity.AssignedTo).ThenInclude(entity => entity.Role)
            .Include(entity => entity.CreatedBy).ThenInclude(entity => entity.Role)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id)
            ?? throw new ArgumentNullException($"Task is not found with ID '{request.Dto.Id}'.");
        var send = task.AssignedToId != request.Dto.AssignedToId;

        if (task.Status == EDocStatus.Close || task.IsCanceled)
            throw new InvalidOperationException(
                $"Task is already {(task.Status == EDocStatus.Close ? "closed" : "canceled")}. It is not allowed to update."
                );

        if (task.AssignedToId != request.Dto.AssignedToId)
            task.AssignedTo = await dbContext.Users
                .FirstOrDefaultAsync(entity => entity.Id == request.Dto.AssignedToId)
                ?? throw new ArgumentNullException($"User is not found with ID '{request.Dto.AssignedToId}'.");

        if (!task.IsCompleted && request.Dto.IsCompleted == true)
            task.CompletedAt = DateTimeOffset.UtcNow;

        task.Title = request.Dto.Title;
        task.Description = request.Dto.Description;
        task.NotifyAt = request.Dto.NotifyAt;
        task.DeadlineAt = request.Dto.DeadlineAt;
        task.IsCompleted = request.Dto.IsCompleted;
        task.CompletedComment = request.Dto.CompletedComment;
        task.Priorty = request.Dto.Priorty;
        task.AssignedToId = request.Dto.AssignedToId;

        if (!task.IsCompleted)
        {
            task.CompletedAt = null;
            task.CompletedComment = null;
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        if (send)
            await notificationService.TaskNotificationAsync(task, cancellationToken);

        return mapper.Map<TaskGetDto>(task);
    }
}
