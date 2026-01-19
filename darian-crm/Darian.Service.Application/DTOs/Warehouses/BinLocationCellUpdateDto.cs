namespace Darian.Service.Application.DTOs.Warehouses;

public class BinLocationCellUpdateDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int BinLocationId { get; set; }
}