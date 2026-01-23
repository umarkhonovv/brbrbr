namespace Darian.Service.Application.DTOs.Statistics;

public class RequestStatisticsByWorkerGetDto
{
    public int TotalWorkerCount { get; set; }
    public decimal TotalServicePrice { get; set; }

    public ICollection<RequestStatisticsByWorkerGetDtoLine> Lines { get; set; } = [];
}