using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

public class GetRequestStatisticsQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetRequestStatisticsQuery, RequestStatisticsGetDto>
{
    public async Task<RequestStatisticsGetDto> Handle(GetRequestStatisticsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.ClientRequests.AsQueryable();
        var closedIds = new List<int> { 6, 7, 8, 9 };
        var today = DateOnly.FromDateTime(DateTime.Today);
        var warranty = new List<int> { 1, }.First();
        var nonWarranty = new List<int> { 2, }.First();
        var service = new List<int> { 3, }.First();
        var preSales = new List<int> { 4, }.First();

        if (request.IsCanceled is not null)
            query = query.Where(entity => entity.IsCanceled == request.IsCanceled);

        if (request.WorkerId is not null)
            query = query.Where(entity => entity.WorkerId == request.WorkerId);

        if (request.ItemId is not null)
            query = query.Where(entity => entity.ItemId == request.ItemId);

        if (request.BranchId is not null)
            query = query.Where(entity => entity.BranchId == request.BranchId);

        if (request.FromDocDate is not null)
            query = query.Where(entity => entity.DocDate >= request.FromDocDate);

        if (request.ToDocDate is not null)
            query = query.Where(entity => entity.DocDate <= request.ToDocDate);

        if (request.FromDocDueDate is not null)
            query = query.Where(entity => entity.DueDate >= request.FromDocDueDate);

        if (request.ToDocDueDate is not null)
            query = query.Where(entity => entity.DueDate <= request.ToDocDueDate);

        //var response = new RequestStatisticsGetDto();
        //response.Count = await query.CountAsync(cancellationToken);
        //response.ClosedCount = await query.CountAsync(entity => closedIds.Contains(entity.RequestStatusId));
        //response.OpenedCount = response.Count - response.ClosedCount;
        ////response.OpenedCount = await query.CountAsync(entity => !closedIds.Contains(entity.RequestStatusId));
        //response.OverDueCount = await query.CountAsync(entity => entity.DueDate < today && !closedIds.Contains(entity.RequestStatusId));
        ////response.ClosedOverDueCount = await query.CountAsync(entity => entity.DueDate < today && closedIds.Contains(entity.RequestStatusId));

        //response.WarrantyCount = await query.CountAsync(entity => entity.RequestTypeId == warranty);
        //response.NonWarrantyCount = await query.CountAsync(entity => entity.RequestTypeId == nonWarranty);
        //response.ServiceCount = await query.CountAsync(entity => entity.RequestTypeId == service);
        //response.PreSalesCount = await query.CountAsync(entity => entity.RequestTypeId == preSales);

        var stats = await query
            .GroupBy(entity => 1)
            .Select(entity => new RequestStatisticsGetDto()
            {
                TotalCount = entity.Count(),
                ClosedCount = entity.Count(x => closedIds.Contains(x.RequestStatusId)),
                OpenedCount = entity.Count(x => !closedIds.Contains(x.RequestStatusId)),
                OverDueCount = entity.Count(x => x.DueDate < today && !closedIds.Contains(x.RequestStatusId)),

                WarrantyCount = entity.Count(x => x.RequestTypeId == warranty),
                NonWarrantyCount = entity.Count(x => x.RequestTypeId == nonWarranty),
                ServiceCount = entity.Count(x => x.RequestTypeId == service),
                PreSalesCount = entity.Count(x => x.RequestTypeId == preSales)
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? new RequestStatisticsGetDto();

        return stats;
    }
}