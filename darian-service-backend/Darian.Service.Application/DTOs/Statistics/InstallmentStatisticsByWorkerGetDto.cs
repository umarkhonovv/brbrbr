namespace Darian.Service.Application.DTOs.Statistics;

public class InstallmentStatisticsByWorkerGetDto
{
    public int TotalCount { get; set; }

    public IEnumerable<InstallmentStatisticsByWorkerGetDtoLine> Lines { get; set; } = [];
}
