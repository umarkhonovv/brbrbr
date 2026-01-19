using AutoMapper;
using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

public class CreateRequestCommentCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<CreateRequestCommentCommand, RequestCommentGetDto>
{
    public async Task<RequestCommentGetDto> Handle(CreateRequestCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = mapper.Map<ClientRequestComment>(request.Dto);

        var clientRequest = await dbContext.ClientRequests
            .FirstOrDefaultAsync(entity => entity.Id == comment.ClientRequestId)
            ?? throw new ArgumentNullException($"Request is not found with ID '{comment.ClientRequestId}'.");

        var user = await dbContext.Users
            .FirstOrDefaultAsync(entity => entity.Id == comment.UserId)
            ?? throw new ArgumentNullException($"User is not found with ID '{comment.UserId}'.");

        comment.ClientRequest = clientRequest;
        comment.User = user;
        comment.PostTime = DateTimeOffset.UtcNow;

        await dbContext.AddAsync(comment, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<RequestCommentGetDto>(comment);
    }
}
