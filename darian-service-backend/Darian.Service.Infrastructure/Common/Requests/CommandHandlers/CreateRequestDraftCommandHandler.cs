using AutoMapper;
using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

internal class CreateRequestDraftCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<CreateRequestDraftCommand, RequestDraftGetDto>
{
    public async Task<RequestDraftGetDto> Handle(CreateRequestDraftCommand request, CancellationToken cancellationToken)
    {
        var draft = mapper.Map<ClientRequestDraft>(request.Dto);

        //draft.Client = await dbContext.Clients.FirstOrDefaultAsync(entity => entity.Id == draft.ClientId, cancellationToken)
        //    ?? throw new ArgumentNullException($"Client is not found with ID '{draft.ClientId}'.");

        //draft.RequestDraftStatus = await dbContext.RequestDraftStatus.FirstOrDefaultAsync(entity => entity.Id == 1)
        //    ?? throw new ArgumentNullException();

        //if (draft.ItemGroupId is not null)
        //    draft.ItemGroup = await dbContext.ItemGroups.FirstOrDefaultAsync(entity => entity.Id == draft.ItemGroupId, cancellationToken)
        //        ?? throw new ArgumentNullException($"Item group is not found with ID '{draft.ItemGroupId}'.");

        //if (draft.ItemBrandId is not null)
        //    draft.ItemBrand = await dbContext.ItemBrands.FirstOrDefaultAsync(entity => entity.Id == draft.ItemBrandId)
        //        ?? throw new ArgumentNullException($"Item brand is not found with ID '{draft.ItemBrandId}'.");

        var result = await (
                from client in dbContext.Clients
                where client.Id == draft.ClientId

                from itemGroup in dbContext.ItemGroups
                    .Where(entity => draft.ItemGroupId == null || entity.Id == draft.ItemGroupId)
                    .DefaultIfEmpty()

                from itemBrand in dbContext.ItemBrands
                    .Where(entity => draft.ItemBrandId == null || entity.Id == draft.ItemBrandId)
                    .DefaultIfEmpty()

                from draftStatus in dbContext.RequestDraftStatus
                    .Where(entity => entity.Id == 1)
                    .DefaultIfEmpty()

                select new
                {
                    Client = client,
                    ItemGroup = itemGroup,
                    ItemBrand = itemBrand,
                    DraftStatus = draftStatus
                }
            )
            .FirstOrDefaultAsync(cancellationToken);

        draft.Client = result?.Client ?? throw new ArgumentNullException($"Client is not found with ID '{draft.ClientId}'.");
        draft.RequestDraftStatus = result?.DraftStatus ?? throw new ArgumentNullException($"Draft status is not found.");
        draft.ItemGroup = draft.ItemGroupId is not null
            ? result?.ItemGroup ?? throw new ArgumentNullException($"Item group is not found with ID '{draft.ItemGroupId}'.")
            : null;
        draft.ItemBrand = draft.ItemBrandId is not null
            ? result?.ItemBrand ?? throw new ArgumentNullException($"Item brand is not found with ID '{draft.ItemBrandId}'.")
            : null;

        await dbContext.AddAsync(draft, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<RequestDraftGetDto>(draft);
    }
}
