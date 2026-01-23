namespace Darian.Service.Application.DTOs.Statistics;

public class RequestStatisticsGetDto
{
    public int TotalCount { get; set; }

    public int OpenedCount { get; set; }

    public int ClosedCount { get; set; }

    public int OverDueCount { get; set; }

    public int WarrantyCount { get; set; }
    public int NonWarrantyCount { get; set; }
    public int ServiceCount { get; set; }
    public int PreSalesCount { get; set; }

    //public int ClosedOverDueCount { get; set; }
}