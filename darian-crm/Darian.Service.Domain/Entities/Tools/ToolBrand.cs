using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Tools;

public class ToolBrand : Entity
{
    public string Name { get; set; } = default!;

    public ICollection<Tool> Tools { get; set; } = [];
}