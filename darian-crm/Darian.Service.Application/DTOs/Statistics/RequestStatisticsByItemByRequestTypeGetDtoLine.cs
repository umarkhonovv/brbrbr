namespace Darian.Service.Application.DTOs.Statistics;

public class RequestStatisticsByItemByRequestTypeGetDtoLine
{
    public string Type { get; set; } = default!;
    public int Quantity { get; set; } = default!;
}
