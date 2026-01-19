namespace Darian.Service.Application.DTOs.Statistics;

public class ServicesStatisticsByItemGetDtoLineByService
{
    public int ServiceId { get; set; }
    public string ServiceCode { get; set; } = null!;
    public string ServiceName { get; set; } = null!;

    public decimal? ServicePrice { get; set; }

    public int ServiceTypeId { get; set; }
    public string ServiceType { get; set; } = null!;

    public int ServiceGroupId { get; set; }
    public string ServiceGroup { get; set; } = null!;

    public bool IsCanceled { get; set; }
}
