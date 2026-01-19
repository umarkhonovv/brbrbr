
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Application.DTOs.WriteOffs;

public class WriteOffCreateDto
{
    public int ItemId { get; set; }
    
    public decimal Quantity { get; set; }
    
    public decimal UnitPrice { get; set; }
    
    public int? WarehouseId { get; set; }

    public int? BinLocationId { get; set; }
    
    public int? BinLocationCellId { get; set; }
    
    public int WriteOffReasonId { get; set; }
    
    public string? AssetKey { get; set; }
    
    public int ClientId { get; set; } 
    
    public string? SerialNumber { get; set; } 
    
    public int WriteOffStatusId { get; set; }
    
    public string? Description { get; set; }
    
    public int? WorkerId { get; set; }

    public DateOnly? SalesDate { get; set; }
}