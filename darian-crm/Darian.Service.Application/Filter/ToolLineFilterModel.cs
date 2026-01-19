namespace Darian.Service.Application.Filter;

public class ToolLineFilterModel : FilterPagination
{
    public int? Id { get; set; }

    public int? ToolId { get; set; }

    public int? WorkerId { get; set; }

    public decimal? MinQuantity { get; set; }

    public decimal? MaxQuantity { get; set; }
}