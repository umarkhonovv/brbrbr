using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetWriteOffStatisticsByItemQuery : Filter.Filter, IQuery<List<WriteOffStatisticsByItemGetDto>>
{
    public int? ItemId { get; set; }
    public int? BrandId { get; set; }
    public int? ModelId { get; set; }
    public string? ModelName { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public GetWriteOffStatisticsByItemQuery() => OrderBy = nameof(WriteOffStatisticsByItemGetDto.TotalCount);
}