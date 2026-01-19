using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetRequestStatisticsByBranchesQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetRequestStatisticsByBranchesQuery, List<RequestStatisticsByBranchGetDto>>
{
    public async Task<List<RequestStatisticsByBranchGetDto>> Handle(GetRequestStatisticsByBranchesQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Branches.AsQueryable();
        var closedIds = new List<int> { 6, 7, 8, 9 };
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (request.BranchId is not null)
            query = query.Where(entity => entity.Id == request.BranchId);

        if (request.Branch is not null)
            query = query.Where(entity => EF.Functions.ILike(entity.Name, $"%{request.Branch}%"));

        var entities = query.Select(entity => new RequestStatisticsByBranchGetDto
        {
            BranchId = entity.Id,
            BranchName = entity.Name,

            TotalCount = entity.Requests
                .Where(client =>
                    (request.IsCanceled == null || client.IsCanceled == request.IsCanceled) &&
                    (request.FromDocDate == null || client.DocDate >= request.FromDocDate) &&
                    (request.ToDocDate == null || client.DocDate <= request.ToDocDate) &&
                    (request.FromDocDueDate == null || client.DueDate >= request.FromDocDueDate) &&
                    (request.ToDocDueDate == null || client.DueDate <= request.ToDocDueDate)
                ).Count(),

            ClosedCount = entity.Requests
                .Where(client =>
                    closedIds.Contains(client.RequestStatusId) &&
                    (request.IsCanceled == null || client.IsCanceled == request.IsCanceled) &&
                    (request.FromDocDate == null || client.DocDate >= request.FromDocDate) &&
                    (request.ToDocDate == null || client.DocDate <= request.ToDocDate) &&
                    (request.FromDocDueDate == null || client.DueDate >= request.FromDocDueDate) &&
                    (request.ToDocDueDate == null || client.DueDate <= request.ToDocDueDate)
                ).Count(),

            OpenedCount = entity.Requests
                .Where(client =>
                    !closedIds.Contains(client.RequestStatusId) &&
                    (request.IsCanceled == null || client.IsCanceled == request.IsCanceled) &&
                    (request.FromDocDate == null || client.DocDate >= request.FromDocDate) &&
                    (request.ToDocDate == null || client.DocDate <= request.ToDocDate) &&
                    (request.FromDocDueDate == null || client.DueDate >= request.FromDocDueDate) &&
                    (request.ToDocDueDate == null || client.DueDate <= request.ToDocDueDate)
                ).Count(),

            OverDueCount = entity.Requests.Where(entity => entity.DueDate < today
                    && (request.IsCanceled == null || entity.IsCanceled == request.IsCanceled)).Count(),
        });

        entities = entities.ApplyFilter(request);

        return await entities.ToListAsync(cancellationToken: cancellationToken);
    }
}