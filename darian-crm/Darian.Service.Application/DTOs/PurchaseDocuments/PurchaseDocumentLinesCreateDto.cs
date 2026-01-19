using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.PurchaseDocuments;

public class PurchaseDocumentLinesCreateDto
{
    public int LineNum { get; set; }

    public int ItemId { get; set; }

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public string Currency { get; set; } = null!;

    public EDocObjectType BaseType { get; set; } = 0;

    public int? BaseId { get; set; }

    public int? BaseLineId { get; set; }

    public int WarehouseId { get; set; }

    public int? BinLocationId { get; set; }

    public int? BinLocationCellId { get; set; }
}