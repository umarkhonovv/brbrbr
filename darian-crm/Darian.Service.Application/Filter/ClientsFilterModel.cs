using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.Filter;

public class ClientsFilterModel : FilterPagination
{
    public string? Keyword { get; set; }

    public int? GroupId { get; set; }

    public string? PhoneNumber { get; set; }

    public string? CardCode { get; set; }

    public string? CardName { get; set; }

    public ECardType? CardType { get; set; }
}