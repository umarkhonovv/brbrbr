namespace Darian.Service.Application.DTOs.Statistics;

public class InvoiceStatisticsByItemGetDtoLine
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = default!;
    public string ItemType { get; set; } = default!;
    public int? BrandId { get; set; }
    public string? Brand { get; set; }
    public int? GroupId { get; set; }
    public string? Group { get; set; }
    public int? ModelId { get; set; }
    public string? Model { get; set; }
    public string? TypeOfGood { get; set; }
    public int ItemCount { get; set; }

    public decimal TotalInvoicePrice { get; set; }

    public int TotalInvoiceCount { get; set; }
    public int TotalOpenInvoiceCount { get; set; }
    public int TotalClosedInvoiceCount { get; set; }

    public decimal TotalInvoiceLinePrice { get; set; }

    public int TotalInvoiceLineCount { get; set; }
    public int TotalOpenInvoiceLineCount { get; set; }
    public int TotalClosedInvoiceLineCount { get; set; }
}
