namespace Darian.Service.Application.DTOs.Statistics;

public class InvoiceStatisticsByItemGetDto
{
    public decimal TotalInvoicePrice { get; set; }

    public int TotalInvoiceCount { get; set; }
    public int TotalOpenInvoiceCount { get; set; }
    public int TotalClosedInvoiceCount { get; set; }

    public decimal TotalInvoiceLinePrice { get; set; }

    public int TotalInvoiceLineCount { get; set; }
    public int TotalOpenInvoiceLineCount { get; set; }
    public int TotalClosedInvoiceLineCount { get; set; }

    public int TotalItemsCount { get; set; }

    public IEnumerable<InvoiceStatisticsByItemGetDtoLine> Lines { get; set; } = [];
}
