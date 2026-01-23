using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetServicesStatisticsByItemQuery : Filter.Filter, IQuery<ServicesStatisticsByItemGetDto>
{
    public int? ItemId { get; set; }
    public string? ItemCode { get; set; }
    public int? BrandId { get; set; }
    public string? Brand { get; set; }
    public int? GroupId { get; set; }
    public string? Group { get; set; }
    public string? Model { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public DateOnly? FromDocDueDate { get; set; }
    public DateOnly? ToDocDueDate { get; set; }

    public GetServicesStatisticsByItemQuery() => OrderBy = nameof(ServicesStatisticsByItemGetDtoLine.TotalServiceCount);
}
