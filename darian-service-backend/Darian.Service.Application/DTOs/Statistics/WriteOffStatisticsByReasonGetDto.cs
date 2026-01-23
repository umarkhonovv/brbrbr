namespace Darian.Service.Application.DTOs.Statistics;

public class WriteOffStatisticsByReasonGetDto
{
    public int ReasonId { get; set; }
    public string ReasonName { get; set; } = null!;

    public bool? IsCanceled { get; set; }

    public int TotalCount { get; set; }
    public int PendingCount { get; set; }
    public int CompletedCount { get; set; }
    public int RejectedCount { get; set; }
}