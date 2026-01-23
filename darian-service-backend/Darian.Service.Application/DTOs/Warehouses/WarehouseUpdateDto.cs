namespace Darian.Service.Application.DTOs.Warehouses;

public class WarehouseUpdateDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = null!;
    
    public int? BranchId { get; set; }
}