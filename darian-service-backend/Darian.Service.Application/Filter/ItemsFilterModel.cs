using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.Filter;

public class ItemsFilterModel : FilterPagination
{
    public int? GroupId { get; set; }
    
    public int? BrandId { get; set; }
    
    public string? Model { get; set; }
    
    public EItemType? ItemType { get; set; }
}
