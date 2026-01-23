using AutoMapper;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Common.Tasks.Commands;
using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tasks;
using Darian.Service.Domain.Enums;
using Darian.Service.Domain.Identity;
using Darian.Service.Infrastructure.Common.Exceptions;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tasks.CommandHandlers;

internal class CreateTaskCommandHandler(
    ApplicationDbContext dbContext,
    IUserContext userContext,
    IMapper mapper,
    IPushNotificationService notificationService
    ) : ICommandHandler<CreateTaskCommand, TaskGetDto>
{
    public async Task<TaskGetDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        //if (request.Dto.Type == ETaskType.Request && request.Dto.RequestId is null)
        // throw new InvalidOperationException($"Task type is request. It is required to enter request ID.");

        //if (request.Dto.Type == ETaskType.RequestDraft && request.Dto.RequestDraftId is null)
        //    throw new InvalidOperationException($"Task type is request draft. It is required to enter request draft ID.");
        //if (request.Dto.Type == ETaskType.RequestDraft && (request.Dto.RequestDraftId ?? 0) <= 0)
        //    throw new InvalidOperationException("Task type is request draft. It is required to enter request draft ID.");

        //if (request.Dto.RequestId is not null &&  request.Dto.RequestDraftId is not null)
        //    throw new InvalidOperationException($"It is not allowed to open one task to request and request draft.");
        //if (request.Dto.RequestId != null && request.Dto.RequestDraftId != null)
        //{
        //    throw new InvalidOperationException(
        //        "Only one of RequestId or RequestDraftId can be set."
        //    );
        //}
        //if ((request.Dto.RequestId ?? 0) > 0 && (request.Dto.RequestDraftId ?? 0) > 0)
        //{
        //    throw new InvalidOperationException("Only one of RequestId or RequestDraftId can be set.");
        //}

        var task = mapper.Map<TaskEntity>(request.Dto);
        //var existRequest = task.Type == ETaskType.Request
        //    ? await dbContext.ClientRequests.AnyAsync(entity => entity.Id == task.RequestId, cancellationToken)
        //    : await dbContext.ClientRequestDrafts.AnyAsync(entity => entity.Id == task.RequestDraftId, cancellationToken);
        bool existRequest = true;

        if (task.Type == ETaskType.Request && (task.RequestId ?? 0) > 0)
        {
            // Only validate if a real ID was provided
            existRequest = await dbContext.ClientRequests.AnyAsync(e => e.Id == task.RequestId, cancellationToken);
        }
        else if (task.Type == ETaskType.RequestDraft && (task.RequestDraftId ?? 0) > 0)
        {
            existRequest = await dbContext.ClientRequestDrafts.AnyAsync(e => e.Id == task.RequestDraftId, cancellationToken);
        }

        var userId = userContext.UserId ?? throw new ArgumentNullException($"Creating user is not found.");

        if (!existRequest)
            throw new ArgumentNullException(
                $"{(task.Type == ETaskType.Request ? "Request" : "Request draft" )} is not exist with " +
                $"ID '{(task.Type == ETaskType.Request ? task.RequestId : task.RequestDraftId)}'."
                );

        task.AssignedTo = await dbContext.Users
            .Include(entity => entity.Role)
            .FirstOrDefaultAsync(entity => entity.Id == task.AssignedToId, cancellationToken)
            ?? throw new CustomException(404, $"User is not found with ID '{task.AssignedToId}'.");

        task.CreatedBy = await dbContext.Users
            .Include(entity => entity.Role)
            .FirstOrDefaultAsync(entity => entity.Id == userId, cancellationToken)
            ?? throw new CustomException(404, $"User is not found with ID '{task.CreatedById}'.");

        task.CreatedTime = DateTimeOffset.UtcNow;

        //await dbContext.AddAsync(task, cancellationToken);
        //await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.Add(task);
        dbContext.SaveChanges();

        await notificationService.TaskNotificationAsync(task, cancellationToken);

        return mapper.Map<TaskGetDto>(task);
    }
}
