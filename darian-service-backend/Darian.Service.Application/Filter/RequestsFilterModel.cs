namespace Darian.Service.Application.Filter;

public class RequestsFilterModel : FilterPagination
{
    public int Id { get; set; }

    public int RequestTypeId { get; set; }

    public int RequestStatusId { get; set; }

    public string? ClientName { get; set; }

    public int ServiceTypeId { get; set; }

    public int BranchId { get; set; }

    public int WorkerId { get; set; }

    public int? BrandId { get; set; }
    public string? BrandName { get; set; }

    public int? GroupId { get; set; }
    public string? Group { get; set; }

    public string? Model { get; set; }

    public int? TaskId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public DateOnly DocDate { get; set; }

    public DateOnly DueDate { get; set; }

    public bool IsUrgent { get; set; }

    public bool IsNew { get; set; }

    public bool IsOverDue { get; set; }

    public bool? IsCompleted { get; set; }

    public bool? IsCanceled { get; set; }
}
