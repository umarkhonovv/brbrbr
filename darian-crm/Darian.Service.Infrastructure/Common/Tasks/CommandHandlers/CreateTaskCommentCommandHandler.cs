using AutoMapper;
using Darian.Service.Application.Common.Tasks.Commands;
using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tasks;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tasks.CommandHandlers;

internal class CreateTaskCommentCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<CreateTaskCommentCommand, TaskCommentGetDto>
{
    public async Task<TaskCommentGetDto> Handle(CreateTaskCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = mapper.Map<TaskComment>(request.Dto);
        var existTask = await dbContext.Tasks.AnyAsync(entity => entity.Id == comment.TaskId, cancellationToken);

        if (!existTask)
            throw new ArgumentNullException($"Task is not found with ID '{comment.TaskId}'");

        comment.User = await dbContext.Users.FirstOrDefaultAsync(entity => entity.Id == comment.UserId)
            ?? throw new ArgumentException($"User is not found with ID '{comment.UserId}'.");
        comment.PostTime = DateTimeOffset.UtcNow;

        await dbContext.AddAsync(comment, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<TaskCommentGetDto>(comment);
    }
}
