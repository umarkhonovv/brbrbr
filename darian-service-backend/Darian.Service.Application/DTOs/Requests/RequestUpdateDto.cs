namespace Darian.Service.Application.DTOs.Requests;

public class RequestUpdateDto
{
    public int Id { get; set; }
    public int RequestTypeId { get; set; }
    public int RequestStatusId { get; set; }
    public int ServiceId { get; set; }
    public int ServiceTypeId { get; set; }
    public int ServiceGroupId { get; set; }
    public int WorkerId { get; set; }

    public int? ItemId { get; set; }
    
    public bool IsUrgent { get; set; }
    
    public string? SerialNumber { get; set; }

    public string? WorkerComment { get; set; }

    public List<RequestAssetKeysUpdateDto> Assets { get; set; } = [];
    public List<int> InventoryTransferIds { get; set; } = [];

}