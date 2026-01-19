using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Application.Extensions;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetRequestStatisticsByWorkerQueryHandler(
    ApplicationDbContext dbContext
) : IQueryHandler<GetRequestStatisticsByWorkerQuery, RequestStatisticsByWorkerGetDto>
{
    public async Task<RequestStatisticsByWorkerGetDto> Handle(GetRequestStatisticsByWorkerQuery request, CancellationToken cancellationToken)
    {
        var workers = dbContext.Workers
            .AsNoTracking()
            .AsQueryable();

        // 🟢 Worker-level filterlar
        if (request.WorkerId is not null)
            workers = workers.Where(w => w.Id == request.WorkerId);

        if (!string.IsNullOrWhiteSpace(request.WorkerName))
            workers = workers.Where(w => EF.Functions.ILike(w.Name, $"%{request.WorkerName}%"));

        if (!string.IsNullOrWhiteSpace(request.WorkerCode))
            workers = workers.Where(w => EF.Functions.ILike(w.Code, $"%{request.WorkerCode}%"));

        if (request.WorkerGroupId is not null)
            workers = workers.Where(w => w.GroupId == request.WorkerGroupId);

        if (!string.IsNullOrWhiteSpace(request.WorkerGroup))
            workers = workers.Where(w => EF.Functions.ILike(w.Group.Name, $"%{request.WorkerGroup}%"));

        if (request.WorkerBranchId is not null)
            workers = workers.Where(w => w.BranchId == request.WorkerBranchId);

        if (!string.IsNullOrWhiteSpace(request.WorkerBranch))
            workers = workers.Where(w => EF.Functions.ILike(w.Branch.Name, $"%{request.WorkerBranch}%"));

        var closedIds = new List<int> { 6, 7, 8, 9 };
        var today = DateOnly.FromDateTime(DateTime.Today);

        // 🟡 Request-level filtering logic (ichkarida qo'llanadi)
        Expression<Func<Domain.Entities.Requests.ClientRequest, bool>> requestFilter = r =>
            (request.RequestStatusId == null || r.RequestStatusId == request.RequestStatusId) &&
            (string.IsNullOrWhiteSpace(request.RequestStatus) || EF.Functions.ILike(r.RequestStatus.Name, $"%{request.RequestStatus}%")) &&
            (request.RequestTypeId == null || r.RequestTypeId == request.RequestTypeId) &&
            (string.IsNullOrWhiteSpace(request.RequestType) || EF.Functions.ILike(r.RequestType.Name, $"%{request.RequestType}%")) &&
            (request.ClientId == null || r.ClientId == request.ClientId) &&
            (string.IsNullOrWhiteSpace(request.ClientCardName) || EF.Functions.ILike(r.Client.CardName, $"%{request.ClientCardName}%")) &&
            (request.ServiceId == null || r.ServiceId == request.ServiceId) &&
            (string.IsNullOrWhiteSpace(request.ServiceName) || EF.Functions.ILike(r.ServiceEntity.Name, $"%{request.ServiceName}%")) &&
            (request.ServiceTypeId == null || r.ServiceEntity.ServiceTypeId == request.ServiceTypeId) &&
            (string.IsNullOrWhiteSpace(request.ServiceType) || EF.Functions.ILike(r.ServiceEntity.ServiceType.Name, $"%{request.ServiceType}%")) &&
            (request.ServiceGroupId == null || r.ServiceEntity.ServiceGroupId == request.ServiceGroupId) &&
            (string.IsNullOrWhiteSpace(request.ServiceGroup) || EF.Functions.ILike(r.ServiceEntity.ServiceGroup.Name, $"%{request.ServiceGroup}%")) &&
            (request.FromDocDate == null || r.DocDate >= request.FromDocDate) &&
            (request.ToDocDate == null || r.DocDate <= request.ToDocDate) &&
            (request.FromDocDueDate == null || r.DueDate >= request.FromDocDueDate) &&
            (request.ToDocDueDate == null || r.DueDate <= request.ToDocDueDate) &&
            (request.IsCanceled == null || r.IsCanceled == request.IsCanceled);

        // 🧩 Query natijasi
        var getQuery = workers.Select(w => new RequestStatisticsByWorkerGetDtoLine
        {
            WorkerId = w.Id,
            WorkerName = w.Name,
            WorkerCode = w.Code,
            WorkerBranchId = w.BranchId,
            WorkerBranch = w.Branch.Name,
            WorkerGroupId = w.GroupId,
            WorkerGroup = w.Group.Name,
            WorkerRegion = w.Region,
            WorkerPhoneNumber = w.PhoneNumber,

            // 🔥 Endi faqat filterdan o'tgan requestlar bilan ishlanadi
            TotalRequestsCount = w.Requests.AsQueryable().Where(requestFilter).Count(),
            TotalRequestsPrice = w.Requests.AsQueryable().Where(requestFilter).Sum(r => (decimal?)r.ServiceEntity.Price) ?? 0,
            TotalClosedRequestsCount = w.Requests.AsQueryable().Where(requestFilter).Count(r => closedIds.Contains(r.RequestStatusId)),
            TotalOpenedRequestsCount = w.Requests.AsQueryable().Where(requestFilter).Count(r => !closedIds.Contains(r.RequestStatusId)),
            TotalOverDueRequestsCount = w.Requests.AsQueryable().Where(requestFilter).Count(r => r.DueDate < today)
        });

        getQuery = getQuery.ApplyFilter(request);

        if (request.PageSize is not null && request.PageNumber is not null)
            getQuery = getQuery
                .Skip(request.PageSize.Value * request.PageNumber.Value)
                .Take(request.PageSize.Value);

        var response = new RequestStatisticsByWorkerGetDto
        {
            Lines = await getQuery.ToListAsync(cancellationToken),
        };

        response.TotalWorkerCount = response.Lines.Count;
        response.TotalServicePrice = response.Lines.Sum(x => x.TotalRequestsPrice) ?? 0;

        return response;
    }
}
