namespace Darian.Service.Application.DTOs.Warehouses;

public class BinLocationUpdateDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = null!;
    
    public int WarehouseId { get; set; }
}