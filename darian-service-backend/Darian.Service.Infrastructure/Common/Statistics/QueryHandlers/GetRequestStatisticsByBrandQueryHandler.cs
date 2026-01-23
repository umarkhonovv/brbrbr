using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetRequestStatisticsByBrandQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetRequestStatisticsByBrandQuery, List<RequestStatisticsByBrandGetDto>>
{
    public async Task<List<RequestStatisticsByBrandGetDto>> Handle(GetRequestStatisticsByBrandQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.ClientRequests.AsNoTracking();

        if (request.IsCanceled is not null)
            query = query.Where(entity => entity.IsCanceled == request.IsCanceled);

        if (request.FromDocDate is not null)
            query = query.Where(entity => entity.DocDate >= request.FromDocDate);

        if (request.ToDocDate is not null)
            query = query.Where(entity => entity.DocDate <= request.ToDocDate);

        if (request.FromDocDueDate is not null)
            query = query.Where(entity => entity.DueDate >= request.FromDocDueDate);

        if (request.ToDocDueDate is not null)
            query = query.Where(entity => entity.DueDate <= request.ToDocDueDate);

        if (request.BrandId is not null)
            query = query.Where(entity => entity.Item.BrandId == request.BrandId);

        if (request.BrandName is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Item.Brand.Name, $"%{request.BrandName}%"));

        var filterQuery = query
            .GroupBy(x => new
            {
                //BrandId = x.Item.BrandId,
                BrandName = x.Item.Brand.Name
                ?? x.ItemBrand
                ?? "No Brand"
            })
            .Select(entity => new RequestStatisticsByBrandGetDto
            {
                //BrandId = entity.Key.BrandId,
                BrandName = entity.Key.BrandName,
                RequestCount = entity.Count()
            })
            .ApplyFilter(request);

        return await filterQuery.ToListAsync(cancellationToken);
    }
}
