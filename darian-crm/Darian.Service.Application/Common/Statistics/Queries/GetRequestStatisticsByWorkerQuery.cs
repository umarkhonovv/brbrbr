using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetRequestStatisticsByWorkerQuery : Filter.Filter, IQuery<RequestStatisticsByWorkerGetDto>
{
    public GetRequestStatisticsByWorkerQuery() => OrderBy = nameof(RequestStatisticsByWorkerGetDtoLine.TotalRequestsCount);

    public int? WorkerId { get; set; }
    public string? WorkerCode { get; set; }
    public string? WorkerName { get; set; }
    public int? WorkerGroupId { get; set; }
    public string? WorkerGroup { get; set; }
    public int? WorkerBranchId { get; set; }
    public string? WorkerBranch { get; set; }

    public int? RequestTypeId { get; set; }
    public string? RequestType { get; set; }
    public int? RequestStatusId { get; set; }
    public string? RequestStatus { get; set; }

    public int? ClientId { get; set; }
    public string? ClientCardName { get; set; }

    public int? ServiceId { get; set; }
    public string? ServiceName { get; set; }

    public int? ServiceTypeId { get; set; }
    public string? ServiceType { get; set; }

    public int? ServiceGroupId { get; set; }
    public string? ServiceGroup { get; set; }

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public DateOnly? FromDocDueDate { get; set; }
    public DateOnly? ToDocDueDate { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}
