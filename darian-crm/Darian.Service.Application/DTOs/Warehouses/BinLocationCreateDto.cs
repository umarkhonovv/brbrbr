namespace Darian.Service.Application.DTOs.Warehouses;

public class BinLocationCreateDto
{
    public string Name { get; set; } = null!;

    public int WarehouseId { get; set; }
}