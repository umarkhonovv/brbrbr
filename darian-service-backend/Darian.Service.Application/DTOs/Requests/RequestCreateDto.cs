namespace Darian.Service.Application.DTOs.Requests;

public class RequestCreateDto
{
    public int RequestTypeId { get; set; }

    public int RequestStatusId { get; set; }

    public int ClientId { get; set; }

    public int ServiceId { get; set; }

    public string Description { get; set; } = null!;

    public int WorkerId { get; set; }

    public string? Phone1 { get; set; }

    public bool IsUrgent { get; set; }

    public int BranchId { get; set; }

    public DateOnly DocDate { get; set; }

    public DateOnly DueDate { get; set; }

    public bool IsDelivery { get; set; }

    public int ItemId { get; set; }

    public string? SerialNumber { get; set; }

    public DateOnly SaleDate { get; set; }

    public string? CreatedByUser { get; set; }

    public string? WorkerComment { get; set; }

    public string ItemGroup { get; set; } = default!;
    public string ItemBrand { get; set; } = default!;
    public string ItemModel { get; set; } = default!;

    public List<RequestAssetKeysDto> Assets { get; set; } = []; // ← New line
    public List<int>? InventoryTransferIds { get; set; } = [];
}