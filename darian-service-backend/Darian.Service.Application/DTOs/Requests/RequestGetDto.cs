
using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Application.DTOs.Requests;

public class RequestGetDto
{
    public int Id { get; set; }
    
    public int RequestTypeId { get; set; }

    public string RequestType { get; set; } = null!;

    public int RequestStatusId { get; set; }
    public string RequestStatus { get; set; } = null!;

    public int ClientId { get; set; }
    public string ClientName { get; set; } = null!;
    public string ClientPhoneNumber { get; set; } = null!;

    public string? ClientAddress { get; set; }
    
    public string? Phone1 { get; set; }
    
    public string? ClientPhoneNumber1 { get; set; } 

    public string? ClientPhoneNumber2 { get; set; } 
    
    public string? ClientPhoneNumber3 { get; set; }


    public bool IsUrgent { get; set; } = false;
    
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = null!;
    public string ServiceCode { get; set; } = null!;
    public decimal? ServicePrice { get; set; }
    public int ServiceTypeId { get; set; }
    public string ServiceType { get; set; } = null!;
    public int ServiceGroupId { get; set; }
    public string ServiceGroupName { get; set; } = default!;
    
    public string Description { get; set; } = null!;
    
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = null!;

    public int BranchId { get; set; }
    public string BranchName { get; set; } = null!;
    
    public string DocDate { get; set; }
    public string DueDate { get; set; }
    public bool IsDelivery { get; set; }
    
    public int? ItemId { get; set; }
    public string? ItemName { get; set; }
    
    public int? BrandId { get; set; }
    public string? Brand { get; set; }
    
    public int? GroupId { get; set; }
    public string? Group { get; set; }

    public string? Model { get; set; }
    
    public string? SerialNumber { get; set; }
    
    public string SaleDate { get; set; }
    
    public string? CreatedByUser { get; set; }

    public string? WorkerComment { get; set; }

    public bool IsCompleted { get; set; }

    public string? ModifiedTime { get; set; }

    public string? CloseTime { get; set; }

    public List<RequestCommentGetDto> Comments { get; set; } = [];

    public List<RequestAssetKeys> Assets { get; set; } = []; // New line to include assets

    public List<int> InventoryTransferIds { get; set; } = [];

}