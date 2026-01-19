namespace Darian.Service.Application.Filter;

public class ToolFilterModel : FilterPagination
{
    public int? Id { get; set; }

    public string? Name { get; set; }

    public int? BrandId { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    public decimal? MinOnHand { get; set; }
    public decimal? MaxOnHand { get; set; }
}