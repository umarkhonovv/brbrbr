namespace Darian.Service.Application.Filter;

public class ServicesFilterModel : FilterPagination
{
    public string? Keyword { get; set; }

    public int ServiceTypeId { get; set; }

    public int ServiceGroupId { get; set; }

    public string? Name { get; set; }

    public string? Code { get; set; }

    public bool? IsCanceled { get; set; }
}