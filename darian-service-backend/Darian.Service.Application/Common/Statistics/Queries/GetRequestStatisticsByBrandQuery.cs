using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetRequestStatisticsByBrandQuery : Filter.Filter, IQuery<List<RequestStatisticsByBrandGetDto>>
{
    public int? BrandId { get; set; }
    public string? BrandName { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public DateOnly? FromDocDueDate { get; set; }
    public DateOnly? ToDocDueDate { get; set; }

    public GetRequestStatisticsByBrandQuery() => OrderBy = nameof(RequestStatisticsByBrandGetDto.RequestCount);
}
