using AutoMapper;
using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

internal class UpdateRequestDraftCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<UpdateRequestDraftCommand, RequestDraftGetDto>
{
    public async Task<RequestDraftGetDto> Handle(UpdateRequestDraftCommand request, CancellationToken cancellationToken)
    {
        var closedIds = new List<int> { 6, 7 };

        var response = await (
                from draft in dbContext.ClientRequestDrafts
                    .Where(entity => entity.Id == request.Dto.Id)
                    .Include(entity => entity.Client)
                    .Include(entity => entity.ItemGroup)
                    .Include(entity => entity.ItemBrand)
                    .Include(entity => entity.RequestDraftStatus)
                    .Include(entity => entity.Comments.OrderByDescending(entity => entity.Id))
                        .ThenInclude(entity => entity.User)
                    .DefaultIfEmpty()

                from client in dbContext.Clients
                    .Where(entity => entity.Id == request.Dto.ClientId)
                    .DefaultIfEmpty()

                from itemGroup in dbContext.ItemGroups
                    .Where(entity => request.Dto.ItemGroupId == null || entity.Id == request.Dto.ItemGroupId)
                    .DefaultIfEmpty()

                from itemBrand in dbContext.ItemBrands
                    .Where(entity => request.Dto.ItemBrandId == null || entity.Id == request.Dto.ItemBrandId)
                    .DefaultIfEmpty()

                from draftStatus in dbContext.RequestDraftStatus
                    .Where(entity => entity.Id == request.Dto.RequestDraftStatusId)
                    .DefaultIfEmpty()

                select new
                {
                    Draft = draft,
                    Client = client,
                    ItemGroup = itemGroup,
                    ItemBrand = itemBrand,
                    DraftStatus = draftStatus
                }
            )
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new ArgumentNullException($"Request draft is not found with ID '{request.Dto.Id}'.");

        if (response.Draft is null)
            throw new ArgumentNullException($"Request draft is not found with ID '{request.Dto.Id}'.");

        if (response.Client is null)
            throw new ArgumentNullException($"Client is not found with ID '{request.Dto.ClientId}'.");

        if (request.Dto.ItemGroupId is not null && response.ItemGroup is null)
            throw new ArgumentNullException($"Item group is not found with ID '{request.Dto.ItemGroupId}'.");

        if (request.Dto.ItemBrandId is not null && response.ItemBrand is null)
            throw new ArgumentNullException($"Item brand is not found with ID '{request.Dto.ItemBrandId}'.");

        if (response.DraftStatus is null)
            throw new ArgumentNullException($"Requet draft status is not found with ID '{request.Dto.RequestDraftStatusId}'.");

        if (!closedIds.Contains(response.Draft.RequestDraftStatusId) && closedIds.Contains(response.DraftStatus.Id))
            response.Draft.CloseTime = DateTimeOffset.UtcNow;

        response.Draft.ClientId = response.Client.Id;
        response.Draft.Client = response.Client;

        response.Draft.ItemBrandId = request.Dto.ItemBrandId;
        response.Draft.ItemBrand = request.Dto.ItemBrandId is not null
            ? response.ItemBrand
            : null;

        response.Draft.ItemGroupId = request.Dto.ItemGroupId;
        response.Draft.ItemGroup = request.Dto.ItemGroupId is not null
            ? response.ItemGroup
            : null;

        response.Draft.RequestDraftStatusId = response.DraftStatus.Id;
        response.Draft.RequestDraftStatus = response.DraftStatus;

        response.Draft.ItemModel = request.Dto.ItemModel;
        response.Draft.AccountPhone = request.Dto.AccountPhone;

        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<RequestDraftGetDto>(response.Draft);
    }
}
