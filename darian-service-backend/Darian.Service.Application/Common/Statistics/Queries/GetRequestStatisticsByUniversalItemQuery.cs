using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetRequestStatisticsByUniversalItemQuery : Filter.Filter, IQuery<List<RequestStatisticsByItemGetDto>>
{
    public string? BrandName { get; set; }
    public string? Model { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public DateOnly? FromDocDueDate { get; set; }
    public DateOnly? ToDocDueDate { get; set; }

    public GetRequestStatisticsByUniversalItemQuery() => OrderBy = nameof(RequestStatisticsByItemGetDto.RequestsQuantity);
}
