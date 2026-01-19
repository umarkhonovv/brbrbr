namespace Darian.Service.Application.Filter;

public class BranchesFilterModel : FilterPagination
{
    public string? Keyword { get; set; }
    
    public int RegionId { get; set; }
    
    public string? Name { get; set; }
    
    public string? Code { get; set; }
    
    public string? Address { get; set; }
   
}