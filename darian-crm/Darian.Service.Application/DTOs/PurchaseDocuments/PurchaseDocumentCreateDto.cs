using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.PurchaseDocuments;

public class PurchaseDocumentCreateDto
{
    public int SupplierId { get; set; }

    public ECurrency DocCurrency { get; set; }

    public DateOnly DocDueDate { get; set; }

    public DateOnly DocDate { get; set; }

    public string Comments { get; set; } = null!;

    public List<PurchaseDocumentLinesCreateDto> DocumentLines { get; set; } = [];
}