using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetRequestStatisticsByItemQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetRequestStatisticsByItemQuery, List<RequestStatisticsByItemGetDto>>
{
    public async Task<List<RequestStatisticsByItemGetDto>> Handle(GetRequestStatisticsByItemQuery request, CancellationToken cancellationToken)
    {
        //var query = dbContext.Items.AsQueryable();

        //if (request.BrandId is not null)
        //    query = query.Where(entity => entity.BrandId == request.BrandId);

        //if (request.ItemId is not null)
        //    query = query.Where(entity => entity.Id == request.ItemId);

        //if (request.ModelId is not null)
        //    query = query.Where(entity => entity.ItemModelId == request.ModelId);

        //query = query
        //    .Where(entity => entity.ClientRequests.Count > 0)
        //    .OrderByDescending(entity => entity.ClientRequests.Count);
        ////.Skip(request.Skip).Take(request.PageSize);

        //var entities = query.Select(entity => new RequestStatisticsByItemGetDto
        //{
        //    ItemId = entity.Id,
        //    ItemCode = entity.Code,
        //    GroupId = entity.GroupId,
        //    Group = entity.Group != null ? entity.Group.Name : null,
        //    BrandId = entity.BrandId,
        //    Brand = entity.Brand != null ? entity.Brand.Name : null,
        //    Model = entity.ItemModel != null ? entity.ItemModel.Name : null,
        //    RequestsQuantity = entity.ClientRequests.Count,
        //});

        //return await entities.ToListAsync(cancellationToken);

        // option2
        //var query = from cr in dbContext.ClientRequests
        //            join i in dbContext.Items on cr.ItemId equals i.Id
        //            join s in dbContext.ClientRequestStatuses on cr.RequestStatusId equals s.Id
        //            join g in dbContext.ItemGroups on i.GroupId equals g.Id into gg
        //            from groupJoin in gg.DefaultIfEmpty()
        //            join b in dbContext.ItemBrands on i.BrandId equals b.Id into bb
        //            from brandJoin in bb.DefaultIfEmpty()
        //            group cr by new
        //            {
        //                i.Id,
        //                i.Code,
        //                i.Model,
        //                GroupId = i.GroupId,
        //                Group = groupJoin != null ? groupJoin.Name : null,
        //                BrandId = i.BrandId,
        //                Brand = brandJoin != null ? brandJoin.Name : null
        //            } into g
        //            select new RequestStatisticsByItemGetDto
        //            {
        //                ItemId = g.Key.Id,
        //                ItemCode = g.Key.Code,
        //                Model = g.Key.Model,
        //                GroupId = g.Key.GroupId,
        //                Group = g.Key.Group,
        //                BrandId = g.Key.BrandId,
        //                Brand = g.Key.Brand,
        //                RequestsQuantity = g.Count(),
        //                Stats = g.GroupBy(cr => cr.RequestStatus.Name)
        //                         .Select(sg => new RequestItemsStatLines
        //                         {
        //                             Status = sg.Key,
        //                             Quantity = sg.Count()
        //                         })
        //                         .ToList()
        //            };

        //var result = await query.ToListAsync();

        //return result;


        var closedIds = new List<int> { 6, 7, 8, 9 };
        var today = DateOnly.FromDateTime(DateTime.Today);

        var itemQuery = dbContext.Items.AsQueryable();
        //.Where(item => item.ClientRequests.Any()); // asosiy filter

        var query = itemQuery
            .Where(entity => entity.ClientRequests.Count > 0)
            .Select(item => new RequestStatisticsByItemGetDto
            {
                ItemId = item.Id,
                ItemCode = item.Code,
                Model = item.ItemModel != null ? item.ItemModel.Name : item.Model,
                GroupId = item.GroupId,
                Group = item.Group!.Name,
                BrandId = item.BrandId,
                Brand = item.Brand!.Name,
                RequestsQuantity = item.ClientRequests.Where(entity => (request.IsCanceled == null || entity.IsCanceled == request.IsCanceled)
                    && (request.FromDocDate == null || entity.DocDate >= request.FromDocDate)
                    && (request.ToDocDate == null || entity.DocDate <= request.ToDocDate) &&
                        (request.FromDocDueDate == null || entity.DueDate >= request.FromDocDueDate) &&
                        (request.ToDocDueDate == null || entity.DueDate <= request.ToDocDueDate)).Count(),
                OpenedCount = item.ClientRequests.Where(entity => !closedIds.Contains(entity.RequestStatusId)
                    && (request.IsCanceled == null || entity.IsCanceled == request.IsCanceled)
                    && (request.FromDocDate == null || entity.DocDate >= request.FromDocDate) &&
                        (request.ToDocDate == null || entity.DocDate <= request.ToDocDate) &&
                        (request.FromDocDueDate == null || entity.DueDate >= request.FromDocDueDate) &&
                        (request.ToDocDueDate == null || entity.DueDate <= request.ToDocDueDate)).Count(),
                ClosedCount = item.ClientRequests.Where(entity => (closedIds.Contains(entity.RequestStatusId))
                    && (request.IsCanceled == null || entity.IsCanceled == request.IsCanceled)
                    && (request.FromDocDate == null || entity.DocDate >= request.FromDocDate) &&
                        (request.ToDocDate == null || entity.DocDate <= request.ToDocDate) &&
                        (request.FromDocDueDate == null || entity.DueDate >= request.FromDocDueDate) &&
                        (request.ToDocDueDate == null || entity.DueDate <= request.ToDocDueDate)).Count(),
                OverDueCount = item.ClientRequests.Where(entity => entity.DueDate < today && !closedIds.Contains(entity.RequestStatusId)
                    && (request.IsCanceled == null || entity.IsCanceled == request.IsCanceled)
                    && (request.FromDocDate == null || entity.DocDate >= request.FromDocDate) &&
                        (request.ToDocDate == null || entity.DocDate <= request.ToDocDate) &&
                        (request.FromDocDueDate == null || entity.DueDate >= request.FromDocDueDate) &&
                        (request.ToDocDueDate == null || entity.DueDate <= request.ToDocDueDate)).Count(),
                Stats = dbContext.ClientRequestStatuses
                    .GroupJoin(
                        dbContext.ClientRequests.Where(cr => cr.ItemId == item.Id),
                        status => status.Id,
                        cr => cr.RequestStatusId,
                        (status, requests) => new RequestItemsStatLines
                        {
                            Status = status.Name,
                            Quantity = requests.Count()
                        })
                    .ToList(),
                StatsByRequestType = dbContext.RequestTypes
                    .GroupJoin(
                        dbContext.ClientRequests.Where(cr => cr.ItemId == item.Id),
                        type => type.Id,
                        cr => cr.RequestTypeId,
                        (type, requests) => new RequestStatisticsByItemByRequestTypeGetDtoLine()
                        {
                            Type = type.Name,
                            Quantity = requests.Count(),
                        })
                    .ToList(),

            });

        query = query
            .Where(entity => entity.RequestsQuantity > 0)
            .ApplyFilter(request);

        if (request.ItemId is not null)
            query = query.Where(entity => entity.ItemId == request.ItemId);

        if (request.BrandId is not null)
            query = query.Where(entity => entity.BrandId == request.BrandId);

        if (request.Model is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Model, $"%{request.Model}%"));

        var result = await query.ToListAsync(cancellationToken);

        return result;
    }
}