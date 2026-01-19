namespace Darian.Service.Application.DTOs.Warehouses;

public class WarehouseGetDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = null!;
    
    public string Code { get; set; } = null!;
    
    public int? BranchId { get; set; }
    
    public string? BranchName { get; set; }
}