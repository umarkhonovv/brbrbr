using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.PurchaseDocuments;

public class PurchaseDocumentLinesGetDto
{
    public int Id { get; set; }

    public int PurchaseDocumentId { get; set; }

    public int LineNum { get; set; }

    public int ItemId { get; set; }

    public string? ItemModel { get; set; }

    public string? ItemBrand { get; set; }

    public string? ItemGroup { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public string Currency { get; set; } = null!;

    public EDocObjectType BaseType { get; set; }

    public int? BaseId { get; set; }

    public int? BaseLineId { get; set; }

    public int WarehouseId { get; set; }

    public string? WarehouseName { get; set; }

    public decimal OpenQuantity { get; set; }

    public decimal LineTotal { get; set; }

    public EDocStatus LineStatus { get; set; }

    public int? BinLocationId { get; set; }

    public string? BinLocationName { get; set; }

    public int? BinLocationCellId { get; set; }

    public string? BinLocationCellName { get; set; }
}