namespace Darian.Service.Application.DTOs.Statistics;

public class WriteOffStatisticsGetDto
{
    public int TotalCount { get; set; }

    public int PendingCount { get; set; }

    public int CompletedCount { get; set; }

    public int RejectedCount { get; set; }
    
    public int Approved { get; set; }
}