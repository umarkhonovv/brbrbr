namespace Darian.Service.Application.Filter;

public class CashExpenseFilter : FilterPagination
{
    public int? Id { get; set; }

    public int? CashAccountId { get; set; }

    public bool? IsCompleted { get; set; }
}