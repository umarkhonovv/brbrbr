using AutoMapper;
using Darian.Service.Application.Common.Tasks.Queries;
using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tasks.QueryHandlers;

internal class GetTasksQueryHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetTasksQuery, IEnumerable<TaskGetDto>>
{
    public async Task<IEnumerable<TaskGetDto>> Handle(GetTasksQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Tasks.AsNoTracking();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.Title is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Title, $"%{request.Filter.Title}%"));

        if (request.Filter.IsCompleted is not null)
            query = query.Where(entity => entity.IsCompleted == request.Filter.IsCompleted);

        if (request.Filter.Type is not null)
            query = query.Where(entity => entity.Type == request.Filter.Type);

        if (request.Filter.Status is not null)
            query = query.Where(entity => entity.Status == request.Filter.Status);

        if (request.Filter.Priorty is not null)
            query = query.Where(entity => entity.Priorty == request.Filter.Priorty);

        if (request.Filter.MinDeadline is not null)
            query = query.Where(entity =>
                entity.DeadlineAt >= new DateTimeOffset(request.Filter.MinDeadline.Value.ToDateTime(TimeOnly.MinValue)).ToOffset(TimeSpan.FromHours(0)));

        if (request.Filter.MaxDeadline is not null)
            query = query.Where(entity =>
                entity.DeadlineAt <= new DateTimeOffset(request.Filter.MaxDeadline.Value.ToDateTime(TimeOnly.MinValue)).ToOffset(TimeSpan.FromHours(0)));

        if (request.Filter.AssignedToId is not null)
            query = query.Where(entity => entity.AssignedToId == request.Filter.AssignedToId);

        if (request.Filter.AssignedTo is not null)
            query = query.Where(entity =>
                    EF.Functions.ILike(entity.AssignedTo.FirstName, $"%{request.Filter.AssignedTo}%") ||
                    EF.Functions.ILike(entity.AssignedTo.LastName!, $"%{request.Filter.AssignedTo}%") ||
                    EF.Functions.ILike(entity.AssignedTo.UserName, $"%{request.Filter.AssignedTo}%")
                );

        if (request.Filter.IsOverDue is not null)
            query = request.Filter.IsOverDue == true
                ? query.Where(entity => entity.Status == EDocStatus.Open && entity.DeadlineAt < DateTimeOffset.UtcNow)
                : query.Where(entity => entity.DeadlineAt >= DateTimeOffset.UtcNow || entity.Status == EDocStatus.Close);

        if (request.Filter.CreatedById is not null)
            query = query.Where(entity => entity.CreatedById == request.Filter.CreatedById);

        if (request.Filter.CreatedBy is not null)
            query = query.Where(entity =>
                    EF.Functions.ILike(entity.CreatedBy!.FirstName, $"%{request.Filter.CreatedBy}%") ||
                    EF.Functions.ILike(entity.CreatedBy.LastName!, $"%{request.Filter.CreatedBy}%") ||
                    EF.Functions.ILike(entity.CreatedBy.UserName, $"%{request.Filter.CreatedBy}%")
                );

        if (request.Filter.RequestId is not null)
            query = query.Where(entity => entity.RequestId == request.Filter.RequestId);

        if (request.Filter.RequestDraftId is not null)
            query = query.Where(entity => entity.RequestDraftId == request.Filter.RequestDraftId);

        if (request.Filter.IsCancelled is not null)
            query = query.Where(entity => entity.IsCanceled == request.Filter.IsCancelled);

        if (request.Filter.CommetId is not null)
            query = query.Include(entity => entity.Comments
                .Where(comment =>
                    comment.Id == request.Filter.CommetId
                )
            );

        if (request.Filter.Comment is not null)
            query = query.Include(entity => entity.Comments
                .Where(comment =>
                    EF.Functions.ILike(comment.Comment, $"%{request.Filter.Comment}%")
                )
            );

        if (request.Filter.CommentUserId is not null)
            query = query.Include(entity => entity.Comments
                .Where(comment =>
                    comment.UserId == request.Filter.CommentUserId
                )
            );

        if (request.Filter.CommentUser is not null)
            query = query.Include(entity => entity.Comments
                .Where(comment =>
                    EF.Functions.ILike(comment.User!.FirstName, $"%{request.Filter.CommentUser}%") ||
                    EF.Functions.ILike(comment.User.LastName!, $"%{request.Filter.CommentUser}%") ||
                    EF.Functions.ILike(comment.User.UserName, $"%{request.Filter.CommentUser}%")
                )
            );

        query = query
            //.Include(entity => entity.Comments
            //    .OrderByDescending(comment => comment.Id)
            //)
            .Include(entity => entity.AssignedTo)
                .ThenInclude(entity => entity.Role)
            .Include(entity => entity.CreatedBy)
                .ThenInclude(entity => entity!.Role)
            .Include(entity => entity.Comments)
                .ThenInclude(entity => entity.User)
                    .ThenInclude(entity => entity.Role);

        query = query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize);

        var data = await query.ToListAsync(cancellationToken);
        var dtos = mapper.Map<IEnumerable<TaskGetDto>>(data);

        return dtos;
    }
}
