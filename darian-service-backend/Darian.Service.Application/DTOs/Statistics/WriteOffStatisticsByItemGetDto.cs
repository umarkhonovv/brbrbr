namespace Darian.Service.Application.DTOs.Statistics;

public class WriteOffStatisticsByItemGetDto
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = default!;
    public string? Model { get; set; }

    public int? GroupId { get; set; }
    public string? GroupName { get; set; }
    public int? BrandId { get; set; }
    public string? BrandName { get; set; }

    public decimal TotalQuantity { get; set; }

    public decimal TotalCount { get; set; }
    public decimal PendingCount { get; set; }
    public decimal CompletedCount { get; set; }
    public decimal RejectedCount { get; set; }
    public decimal ApprovedCount { get; set; }
}