namespace Darian.Service.Application.DTOs.Statistics;

public class ServicesStatisticsByItemGetDtoLine
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = default!;
    public string? Model { get; set; }

    public int? GroupId { get; set; }
    public string? Group { get; set; }
    public int? BrandId { get; set; }
    public string? Brand { get; set; }

    public int TotalServiceCount { get; set; }

    public decimal? TotalServicesPrice { get; set; }

    public IEnumerable<ServicesStatisticsByItemGetDtoLineByService> Lines { get; set; } = [];
}
