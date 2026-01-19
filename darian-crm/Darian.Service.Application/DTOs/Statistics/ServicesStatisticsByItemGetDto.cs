namespace Darian.Service.Application.DTOs.Statistics;

public class ServicesStatisticsByItemGetDto
{
    public int TotalServicesCount { get; set; }
    public decimal TotalServicesPrice { get; set; }

    public IEnumerable<ServicesStatisticsByItemGetDtoLine> Lines { get; set; } = [];
}
