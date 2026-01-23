using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetRequestStatisticsByUniversalItemQueryHandler(
    ApplicationDbContext dbContext
) : IQueryHandler<GetRequestStatisticsByUniversalItemQuery, List<RequestStatisticsByItemGetDto>>
{
    public async Task<List<RequestStatisticsByItemGetDto>> Handle(GetRequestStatisticsByUniversalItemQuery request, CancellationToken cancellationToken)
    {
        const int universalItemId = 438;
        var closedIds = new List<int> { 6, 7, 8, 9 };
        var today = DateOnly.FromDateTime(DateTime.Today);

        var query = dbContext.ClientRequests
            .AsNoTracking()
            .Where(cr => cr.ItemId == universalItemId);

        if (request.IsCanceled is not null)
            query = query.Where(cr => cr.IsCanceled == request.IsCanceled);

        if (request.FromDocDate is not null)
            query = query.Where(cr => cr.DocDate >= request.FromDocDate);

        if (request.ToDocDate is not null)
            query = query.Where(cr => cr.DocDate <= request.ToDocDate);

        if (request.FromDocDueDate is not null)
            query = query.Where(cr => cr.DueDate >= request.FromDocDueDate);

        if (request.ToDocDueDate is not null)
            query = query.Where(cr => cr.DueDate <= request.ToDocDueDate);

        if (!string.IsNullOrEmpty(request.BrandName))
            query = query.Where(cr => EF.Functions.ILike(cr.ItemBrand!, $"%{request.BrandName}%"));

        if (!string.IsNullOrEmpty(request.Model))
            query = query.Where(cr => EF.Functions.ILike(cr.ItemModel!, $"%{request.Model}%"));

        // (Brand + Group + Model)
        var groupedQuery =
            from cr in query
            where cr.ItemId == 438
            group cr by new
            {
                Brand = cr.ItemBrand,
                Group = cr.ItemGroup,
                Model = cr.ItemModel,
                ItemCode = cr.Item.Code,
            }
            into g
            select new RequestStatisticsByItemGetDto
            {
                ItemId = universalItemId,
                ItemCode = "UNIVERSAL-ITEM " + g.Key.ItemCode,
                Brand = g.Key.Brand,
                Group = g.Key.Group,
                Model = g.Key.Model,

                RequestsQuantity = g.Count(),

                OpenedCount = g.Count(x => !closedIds.Contains(x.RequestStatusId)),
                ClosedCount = g.Count(x => closedIds.Contains(x.RequestStatusId)),
                OverDueCount = g.Count(x => !closedIds.Contains(x.RequestStatusId) && x.DueDate < today),

                Stats = g.GroupBy(x => x.RequestStatus.Name)
                    .Select(sg => new RequestItemsStatLines
                    {
                        Status = sg.Key,
                        Quantity = sg.Count()
                    })
                    .ToList(),

                StatsByRequestType = g.GroupBy(x => x.RequestType.Name)
                    .Select(sg => new RequestStatisticsByItemByRequestTypeGetDtoLine
                    {
                        Type = sg.Key,
                        Quantity = sg.Count()
                    })
                    .ToList()
            };

        var result = await groupedQuery
            .ApplyFilter(request)
            .ToListAsync(cancellationToken);

        return result;
    }
}
