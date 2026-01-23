using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Invoices;

public class InvoiceLineGetDto
{
    public int Id { get; set; }

    public int LineNum { get; set; }

    public int ItemId { get; set; }

    public int? ItemGroupId { get; set; }
    public string? ItemGroup { get; set; }

    public int? ItemBrandId { get; set; }
    public string? ItemBrand { get; set; }

    public string? ItemModel { get; set; }
    public string? TypeOfGood { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public decimal LineTotal { get; set; }

    public int WarehouseId { get; set; }

    public string? WarehouseName { get; set; }

    public ECurrency Currency { get; set; }

    public int InvoiceId { get; set; }
}