using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetWriteOffStatisticsByReasonQuery : Filter.Filter, IQuery<List<WriteOffStatisticsByReasonGetDto>>
{
    public int? ReasonId { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public DateOnly? FromSalesDate { get; set; }
    public DateOnly? ToSalesDate { get; set; }

    public GetWriteOffStatisticsByReasonQuery() => OrderBy = nameof(WriteOffStatisticsByReasonGetDto.TotalCount);
}