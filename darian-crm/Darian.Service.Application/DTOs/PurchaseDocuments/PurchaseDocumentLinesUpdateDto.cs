namespace Darian.Service.Application.DTOs.PurchaseDocuments;

public class PurchaseDocumentLinesUpdateDto
{
    //public int Id { get; set; }
    
    public int LineNum { get; set; }

    public int ItemId { get; set; }
    
    public decimal Quantity { get; set; }

    public decimal Price { get; set; }
    
    public int WarehouseId { get; set; }
    
    public int? BinLocationId { get; set; }

    public int? BinLocationCellId { get; set; }
}