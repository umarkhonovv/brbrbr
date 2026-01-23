namespace Darian.Service.Application.DTOs.Tools;

public class ToolLineGetDto
{
    public int Id { get; set; }

    public int ToolId { get; set; }
    public string ToolName { get; set; } = default!;
    public string ToolCode { get; set; } = default!;

    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = default!;
    public string WorkerCode { get; set; } = default!;

    public decimal Quantity { get; set; }
}