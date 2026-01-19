namespace Darian.Service.Application.Filter;

public class CashAccountFilter : FilterPagination
{
    public int? Id { get; set; }
    public string? AccountName { get; set; }
}