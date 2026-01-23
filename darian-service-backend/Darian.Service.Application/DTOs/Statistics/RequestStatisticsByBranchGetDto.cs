namespace Darian.Service.Application.DTOs.Statistics;

public class RequestStatisticsByBranchGetDto
{
    public int BranchId { get; set; }
    public string BranchName { get; set; } = default!;

    public int TotalCount { get; set; }
    public int OpenedCount { get; set; }
    public int ClosedCount { get; set; }
    public int OverDueCount { get; set; }
}