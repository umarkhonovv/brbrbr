using AutoMapper;
using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

internal class CreateRequestDraftCommentCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<CreateRequestDraftCommentCommand, RequestDraftCommentGetDto>
{
    public async Task<RequestDraftCommentGetDto> Handle(CreateRequestDraftCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = mapper.Map<ClientRequestDraftComment>(request.Dto);

        var response = await (
            from user in dbContext.Users
                .Where(entity => entity.Id == request.Dto.UserId)
                .DefaultIfEmpty()

            from draft in dbContext.ClientRequestDrafts
                .Where(entity => entity.Id == request.Dto.RequestDraftId)
                .DefaultIfEmpty()
            select new
            {
                User = user,
                Draft = draft,
            })
            .FirstOrDefaultAsync(cancellationToken);

        comment.ClientRequestDraft = response?.Draft ?? throw new ArgumentNullException($"Draft is not found with ID '{request.Dto.RequestDraftId}'.");
        comment.User  = response?.User ?? throw new ArgumentNullException($"User is not found with ID '{request.Dto.UserId}'.");

        comment.PostTime = DateTimeOffset.UtcNow;

        await dbContext.AddAsync(comment, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<RequestDraftCommentGetDto>(comment);
    }
}
