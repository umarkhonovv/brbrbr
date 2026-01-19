using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.Tools;

public class ToolLine : Entity
{
    public int ToolId { get; set; }
    public Tool Tool { get; set; } = default!;

    public int WorkerId { get; set; }
    public Worker Worker { get; set; } = default!;

    public decimal Quantity { get; set; }
}