using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetInvoiceStatisticsByItemQuery : Filter.Filter, IQuery<InvoiceStatisticsByItemGetDto>
{
    public EItemType? ItemType { get; set; }
    //public int? ItemId { get; set; }
    //public int? ItemModelId { get; set; }
    //public string? ItemModel { get; set; }
    //public int? ItemBrandId { get; set; }
    //public string? ItemBrand { get; set; }
    //public int? ItemGroupId { get; set; }
    //public string? ItemGroup { get; set; }

    public bool? IsCanceled { get; set; } = false;

    public DateOnly? FromDocDate { get; set; }
    public DateOnly? ToDocDate { get; set; }

    public DateOnly? FromDocDueDate { get; set; }
    public DateOnly? ToDocDueDate { get; set; }

    public GetInvoiceStatisticsByItemQuery() => OrderBy = nameof(InvoiceStatisticsByItemGetDtoLine.TotalInvoiceCount);
}
