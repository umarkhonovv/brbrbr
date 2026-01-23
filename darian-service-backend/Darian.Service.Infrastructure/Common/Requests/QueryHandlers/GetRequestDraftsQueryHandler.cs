using Darian.Service.Application.Common.Requests.Queries;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.QueryHandlers;

internal class GetRequestDraftsQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetRequestDraftsQuery, List<RequestDraftGetDto>>
{
    public async Task<List<RequestDraftGetDto>> Handle(GetRequestDraftsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.ClientRequestDrafts.AsNoTracking();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.ClientId is not null)
            query = query.Where(entity => entity.ClientId == request.Filter.ClientId);

        if (request.Filter.Client is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Client.CardName, $"%{request.Filter.Client}%")
                || EF.Functions.ILike(entity.Client.CardCode, $"%{request.Filter.Client}%"));

        if (request.Filter.ItemGroupId is not null)
            query = query.Where(entity => entity.ItemGroupId == request.Filter.ItemGroupId);

        if (request.Filter.ItemGroup is not null)
            query = query.Where(entity => entity.ItemGroup != null
                && EF.Functions.ILike(entity.ItemGroup.Name, $"%{request.Filter.ItemGroup}%"));

        if (request.Filter.ItemBrandId is not null)
            query = query.Where(entity => entity.ItemBrandId == request.Filter.ItemBrandId);

        if (request.Filter.ItemBrand is not null)
            query = query.Where(entity => entity.ItemBrand != null
                && EF.Functions.ILike(entity.ItemBrand.Name, $"%{request.Filter.ItemBrand}%"));

        if (request.Filter.ItemModel is not null)
            query = query.Where(entity => entity.ItemModel != null
                && EF.Functions.ILike(entity.ItemModel, $"%{request.Filter.ItemModel}%"));

        if (request.Filter.RequestDraftStatusId is not null)
            query = query.Where(entity => entity.RequestDraftStatusId == request.Filter.RequestDraftStatusId);

        if (request.Filter.RequestDraftStatus is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.RequestDraftStatus.Name, $"%{request.Filter.RequestDraftStatus}%"));

        var filterQuery = query.Select(entity => new RequestDraftGetDto
        {
            Id = entity.Id,

            ClientId = entity.ClientId,
            ClientCardCode = entity.Client.CardCode,
            ClientCardName = entity.Client.CardName,
            ClientAddress = entity.Client.Address,
            ClientCardType = entity.Client.CardType.ToString(),
            ClientPhoneNumber = entity.Client.PhoneNumber,
            ClientAccountPhone = entity.Client.AccountPhone,

            ItemGroupId = entity.ItemGroupId,
            ItemGroup = entity.ItemGroup != null ? entity.ItemGroup.Name : null,
            ItemBrandId = entity.ItemBrandId,
            ItemBrand = entity.ItemBrand != null ? entity.ItemBrand.Name : null,
            ItemModel = entity.ItemModel,

            AccountPhone = entity.AccountPhone,

            RequestDraftStatusId = entity.RequestDraftStatusId,
            RequestDraftStatus = entity.RequestDraftStatus.Name,
            CreatedTime = entity.CreatedTime.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss"),

            CloseTime = entity.CloseTime != null
                ? entity.CloseTime.Value.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss")
                : null,

            Comments = entity.Comments
                .Where(comment => (request.Filter.CommetId == null || request.Filter.CommetId == comment.Id)
                    && (request.Filter.Comment == null || EF.Functions.ILike(comment.Comment, $"%{request.Filter.Comment}%"))
                    && (request.Filter.CommentUserId == null || request.Filter.CommentUserId == comment.UserId)
                    && (request.Filter.CommentUser == null || EF.Functions.ILike(comment.User.FirstName, $"%{request.Filter.CommentUser}%")
                        || EF.Functions.ILike(comment.User.UserName, $"%{request.Filter.CommentUser}%"))
                )
                .Select(comment => new RequestDraftCommentGetDto
                {
                    Id = comment.Id,
                    Comment = comment.Comment,
                    UserId = comment.UserId,
                    FirstName = comment.User.FirstName,
                    LastName = comment.User.LastName,
                    UserName = comment.User.UserName,
                    PostTime = comment.PostTime.ToOffset(TimeSpan.FromHours(5)).ToString("dd-MM-yyyy HH-mm-ss"),
                    RequestDraftId = comment.ClientRequestDraftId,
                })
                .OrderByDescending(comment => comment.Id)
                .ToList(),
        });

        var data = await filterQuery
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize)
            .ToListAsync(cancellationToken);

        return data;
    }
}
