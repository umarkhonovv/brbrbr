using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.Writeoffs;

public class WriteOff : AuditableEntity
{
    public string? Code { get; set; }
    
    public int ItemId { get; set; }
    
    public Item Item { get; set; } = null!;
    
    public decimal Quantity { get; set; }
    
    public string? SerialNumber { get; set; } 
    
    public decimal UnitPrice { get; set; }
    
    public DateOnly DocDate { get; set; } = DateOnly.FromDateTime(DateTime.Now);

    public DateOnly? SalesDate { get; set; }
    
    public string? AssetKey { get; set; }
    
    public int? WarehouseId { get; set; }
    
    public Warehouse? Warehouse { get; set; }
    
    public int? BinLocationId { get; set; }
    
    public BinLocation? BinLocation { get; set; }
    
    public int? BinLocationCellId { get; set; }
    
    public BinLocationCell? BinLocationCell { get; set; }
    
    public int WriteOffReasonId { get; set; }
    
    public int? ClientId { get; set; }
    
    public Client? Client { get; set; } 
    
    public WriteOffReason WriteOffReason { get; set; } = null!;
    
    public int WriteOffStatusId { get; set; }
    
    public WriteOffStatus WriteOffStatus { get; set; } = null!;
    
    public string? Description { get; set; }
    
    public int? WorkerId { get; set; }
    
    public Worker? Worker { get; set; }
}