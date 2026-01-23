namespace Darian.Service.Application.DTOs.Statistics;

public class RequestStatisticsByBrandGetDto
{
    //public int? BrandId { get; set; }

    public string? BrandName { get; set; }

    public int RequestCount { get; set; }
}
