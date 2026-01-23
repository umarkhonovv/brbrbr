namespace Darian.Service.Application.DTOs.Warehouses;

public class BinLocationGetDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public int? WarehouseId { get; set; }

    public string? WarehouseName { get; set; }
}