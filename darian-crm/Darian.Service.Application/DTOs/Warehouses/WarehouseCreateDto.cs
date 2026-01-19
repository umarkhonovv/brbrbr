namespace Darian.Service.Application.DTOs.Warehouses;

public class WarehouseCreateDto
{
    public string Name { get; set; } = null!;
    
    public int? BranchId { get; set; }
}