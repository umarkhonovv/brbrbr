namespace Darian.Service.Application.Filter;

public class WorkersFilterModel : FilterPagination
{
    public int? Id { get; set; }

    public string? Keyword { get; set; }
    
    public int BranchId { get; set; }
    
    public int GroupId { get; set; }
    
    public string? Name { get; set; }
    
    public string? PhoneNumber { get; set; }
    
    public string? Region { get; set; }

    public string? Status { get; set; }
}