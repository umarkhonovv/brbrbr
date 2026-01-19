namespace Darian.Service.Application.DTOs.Warehouses;

public class BinLocationCellsGetDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;
    
    public int? BinLocationId { get; set; }
    
    public string? BinLocationName { get; set; }
}