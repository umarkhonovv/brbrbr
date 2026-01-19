using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetWriteOffStatisticsQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetWriteOffStatisticsQuery, WriteOffStatisticsGetDto>
{
    public async Task<WriteOffStatisticsGetDto> Handle(GetWriteOffStatisticsQuery request, CancellationToken cancellationToken)
    {
        var response = new WriteOffStatisticsGetDto();
        var pending = new List<int> { 1, }.First();
        var completed = new List<int> { 4, }.First();
        var rejected = new List<int> { 3, }.First();
        var approved = new List<int> { 2, }.First();
        var query = dbContext.WriteOffs.AsQueryable();

        if (request.FromDocDate is not null)
            query = query.Where(entity => entity.DocDate >= request.FromDocDate);

        if (request.ToDocDate is not null)
            query = query.Where(entity => entity.DocDate <= request.ToDocDate);

        if (request.IsCanceled is not null)
            query = query.Where(entity => entity.IsCanceled == request.IsCanceled);

        if (request.ItemId is not null)
            query = query.Where(entity => entity.ItemId == request.ItemId);

        if (request.ReasonId is not null)
            query = query.Where(entity => entity.WriteOffReasonId == request.ReasonId);

        response.TotalCount = await query.CountAsync(cancellationToken);
        response.PendingCount = await query.CountAsync(entity => entity.WriteOffStatusId == pending, cancellationToken);
        response.CompletedCount = await query.CountAsync(entity => entity.WriteOffStatusId == completed, cancellationToken);
        response.RejectedCount = await query.CountAsync(entity => entity.WriteOffStatusId == rejected, cancellationToken);
        response.Approved= await query.CountAsync(entity => entity.WriteOffStatusId == approved, cancellationToken);

        return response;
    }
}