namespace Darian.Service.Application.DTOs.Tools;

public class ToolLineCreateDto
{
    public int ToolId { get; set; }
    public int WorkerId { get; set; }

    public decimal Quantity { get; set; }
}