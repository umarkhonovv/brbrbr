using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetWriteOffStatisticsQuery : IQuery<WriteOffStatisticsGetDto>
{
    public bool? IsCanceled { get; set; } = false;

    public int? ReasonId { get; set; }
    public int? ItemId { get; set; }

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }
}