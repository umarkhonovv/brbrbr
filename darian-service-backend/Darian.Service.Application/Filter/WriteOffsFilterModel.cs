namespace Darian.Service.Application.Filter;

public class WriteOffsFilterModel : FilterPagination
{
    public int? id { get; set; } 
    
    public string? ItemName { get; set; }

    public string? WarehouseName { get; set; }
    
    public int? WriteOffReasonId { get; set; }

    public int? WriteOffStatusId { get; set; }

    public string? WorkerName { get; set; }
    
    public int? WorkerId { get; set; }

    public bool? IsCanceled { get; set; }    
}