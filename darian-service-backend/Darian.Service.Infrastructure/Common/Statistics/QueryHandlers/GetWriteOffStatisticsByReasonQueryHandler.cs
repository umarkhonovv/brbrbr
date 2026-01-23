using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetWriteOffStatisticsByReasonQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetWriteOffStatisticsByReasonQuery, List<WriteOffStatisticsByReasonGetDto>>
{
    public async Task<List<WriteOffStatisticsByReasonGetDto>> Handle(GetWriteOffStatisticsByReasonQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.WriteOffReasons.AsQueryable();
        var pending = new List<int> { 1, }.First();
        var completed = new List<int> { 4, }.First();
        var rejected = new List<int> { 3, }.First();

        if (request.ReasonId is not null)
            query = query.Where(entity => entity.Id == request.ReasonId);

        var entities = query.Select(entity => new WriteOffStatisticsByReasonGetDto
        {
            ReasonId = entity.Id,
            ReasonName = entity.Name,

            TotalCount = entity.WriteOffs
                .Where(writeOff =>
                    (request.IsCanceled == null || request.IsCanceled == writeOff.IsCanceled) &&
                    (request.FromDocDate == null || writeOff.DocDate >= request.FromDocDate) &&
                    (request.ToDocDate == null || writeOff.DocDate <= request.ToDocDate) &&
                    (request.FromSalesDate == null || writeOff.SalesDate >= request.FromSalesDate) &&
                    (request.ToSalesDate == null || writeOff.SalesDate <= request.ToSalesDate)
                ).Count(),

            CompletedCount = entity.WriteOffs
                .Where(writeOff =>
                    writeOff.WriteOffStatusId == completed &&
                    (request.IsCanceled == null || request.IsCanceled == writeOff.IsCanceled) &&
                    (request.FromDocDate == null || writeOff.DocDate >= request.FromDocDate) &&
                    (request.ToDocDate == null || writeOff.DocDate <= request.ToDocDate) &&
                    (request.FromSalesDate == null || writeOff.SalesDate >= request.FromSalesDate) &&
                    (request.ToSalesDate == null || writeOff.SalesDate <= request.ToSalesDate)
                ).Count(),

            PendingCount = entity.WriteOffs
                .Where(writeOff =>
                    writeOff.WriteOffStatusId == pending &&
                    (request.IsCanceled == null || request.IsCanceled == writeOff.IsCanceled) &&
                    (request.FromDocDate == null || writeOff.DocDate >= request.FromDocDate) &&
                    (request.ToDocDate == null || writeOff.DocDate <= request.ToDocDate) &&
                    (request.FromSalesDate == null || writeOff.SalesDate >= request.FromSalesDate) &&
                    (request.ToSalesDate == null || writeOff.SalesDate <= request.ToSalesDate)
                ).Count(),

            RejectedCount = entity.WriteOffs
                .Where(writeOff =>
                    writeOff.WriteOffStatusId == rejected &&
                    (request.IsCanceled == null || request.IsCanceled == writeOff.IsCanceled) &&
                    (request.FromDocDate == null || writeOff.DocDate >= request.FromDocDate) &&
                    (request.ToDocDate == null || writeOff.DocDate <= request.ToDocDate) &&
                    (request.FromSalesDate == null || writeOff.SalesDate >= request.FromSalesDate) &&
                    (request.ToSalesDate == null || writeOff.SalesDate <= request.ToSalesDate)
                ).Count(),
        });

        entities = entities.ApplyFilter(request);

        return await entities.ToListAsync(cancellationToken);
    }
}