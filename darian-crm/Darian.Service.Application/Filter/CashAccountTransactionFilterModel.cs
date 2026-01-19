using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.Filter;

public class CashAccountTransactionFilterModel : Filter
{
    public int? Id { get; set; }

    public int? CashAccountId { get; set; }

    //public int? UserId { get; set; }

    //public ETransactionType? TransactionType { get; set; }

    //public ESourceType? SourceType { get; set; }
}
