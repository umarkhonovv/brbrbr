namespace Darian.Service.Application.DTOs.PurchaseDocuments;

public class PurchaseDocumentUpdateDto
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public DateOnly DocDueDate { get; set; }

    public DateOnly DocDate { get; set; }

    public string Comments { get; set; } = null!;

    public List<PurchaseDocumentLinesUpdateDto> DocumentLines { get; set; } = [];
}