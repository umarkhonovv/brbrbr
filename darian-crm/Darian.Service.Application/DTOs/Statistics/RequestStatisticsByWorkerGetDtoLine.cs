namespace Darian.Service.Application.DTOs.Statistics;

public class RequestStatisticsByWorkerGetDtoLine
{
    public int? WorkerId { get; set; }
    public string? WorkerCode { get; set; }
    public string? WorkerName { get; set; }
    public string? WorkerPhoneNumber { get; set; }
    public int? WorkerGroupId { get; set; }
    public string? WorkerGroup { get; set; }
    public int? WorkerBranchId { get; set; }
    public string? WorkerBranch { get; set; }
    public string? WorkerRegion { get; set; }

    public int TotalRequestsCount { get; set; }
    public int TotalOpenedRequestsCount { get; set; }
    public int TotalClosedRequestsCount { get; set; }
    public int TotalOverDueRequestsCount { get; set; }

    public decimal? TotalRequestsPrice { get; set; }
}