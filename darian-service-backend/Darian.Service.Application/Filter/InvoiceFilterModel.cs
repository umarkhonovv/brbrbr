using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.Filter;

public class InvoiceFilterModel : FilterPagination
{
    public int? Id { get; set; }

    public int? StatusId { get; set; }

    public bool? IsCanceled { get; set; }

    public EDocStatus? DocStatus { get; set; }
}
