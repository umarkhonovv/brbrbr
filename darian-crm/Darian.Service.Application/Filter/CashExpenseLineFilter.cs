namespace Darian.Service.Application.Filter;

public class CashExpenseLineFilter : FilterPagination
{
    public int? Id { get; set; }
    public int? CashExpenseId { get; set; }
    //public int? UserId { get; set; }
    public int? WorkerId { get; set; }
}
