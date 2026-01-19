using AutoMapper;
using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.QueryHandlers;

internal class GetRequestCommentsQueryHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetRequestCommentsQuery, List<RequestCommentGetDto>>
{
    public async Task<List<RequestCommentGetDto>> Handle(GetRequestCommentsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.ClientRequestComments
            .Include(entity => entity.User)
            .AsNoTracking();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.UserId is not null)
            query = query.Where(entity => entity.UserId == request.Filter.UserId);

        if (request.Filter.RequestId is not null)
            query = query.Where(entity => entity.ClientRequestId == request.Filter.RequestId);

        if (request.Filter.Comment is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Comment, $"%{request.Filter.Comment}%"));

        if (request.Filter.User is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.User.FirstName, $"%{request.Filter.User}%")
                || EF.Functions.ILike(entity.User.LastName, $"%{request.Filter.User}%")
                || EF.Functions.ILike(entity.User.UserName, $"%{request.Filter.User}%"));

        var data = await query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize)
            .ToListAsync(cancellationToken);

        return mapper.Map<List<RequestCommentGetDto>>(data);
    }
}
