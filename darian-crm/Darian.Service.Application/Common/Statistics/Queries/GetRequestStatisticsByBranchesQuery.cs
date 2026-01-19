using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetRequestStatisticsByBranchesQuery : Filter.Filter, IQuery<List<RequestStatisticsByBranchGetDto>>
{
    public int? BranchId { get; set; }
    public string? Branch { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public DateOnly? FromDocDueDate { get; set; }
    public DateOnly? ToDocDueDate { get; set; }

    public GetRequestStatisticsByBranchesQuery() => OrderBy = nameof(RequestStatisticsByBranchGetDto.TotalCount);
}