using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Domain.Entities.Tasks;
using Darian.Service.Domain.Entities.Usages;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.Requests;

public class ClientRequest : AuditableEntity
{
    public int RequestTypeId { get; set; }

    public RequestType RequestType { get; set; } = null!;

    public int RequestStatusId { get; set; }
    public RequestStatus RequestStatus { get; set; } = null!;

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int ServiceId { get; set; }
    public ServiceEntity ServiceEntity { get; set; } = null!;
    
    public int BranchId { get; set; }
    
    public Branch Branch { get; set; } = null!;

    public string Description { get; set; } = null!;
    
    public string? Phone1 { get; set; }
    
    public int WorkerId { get; set; }
    public Worker Worker { get; set; } = null!;

    public DateOnly DocDate { get; set; }
    public DateOnly DueDate { get; set; }
    public bool IsDelivery { get; set; }
    
    public bool IsUrgent { get; set; }
    
    public DateOnly SaleDate { get; set; }
    
    public int? ItemId { get; set; }
    
    public Item? Item { get; set; }
    
    public string? ItemGroup { get; set; }
    
    public string? ItemBrand { get; set; }
    
    public string? ItemModel { get; set; }
    
    public string? SerialNumber { get; set; }
    
    public string? CreatedByWho { get; set; }

    public string? WorkerComment { get; set; }

    public DateTimeOffset? CloseTime { get; set; }

    public CashExpenseLine? CashExpenseLine { get; set; }
    
    public List<RequestAssetKeys> Assets { get; set; } = []; // ← New line
    
    public List<Usage> Usages { get; set; } = [];

    public List<ClientRequestComment> Comments { get; set; } = [];

    public List<TaskEntity> Tasks { get; set; } = [];

    public List<InventoryTransfer> InventoryTransfers { get; set; } = [];
}