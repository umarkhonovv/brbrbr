namespace Darian.Service.Application.Filter;

public class InstallmentFilter : FilterPagination
{
    public int? Id { get; set; }
    public int? ItemId { get; set; }
    public string? ItemName { get; set; }
    public int? ClientId { get; set; }
    public int? UserId { get; set; }
    public int? WorkerId { get; set; }

    public DateOnly? SalesDate { get; set; }
    public DateOnly? InstallationDate { get; set; }
    public DateOnly? WarrantyDate { get; set; }
}