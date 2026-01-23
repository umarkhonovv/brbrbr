using Darian.Service.Domain.Common.Entities;
using System.Text.Json.Serialization;

namespace Darian.Service.Domain.Entities.Tools;

public class ToolAsset : Entity
{
    public string Key { get; set; } = null!;

    // Foreign key
    public int? ToolId { get; set; }

    [JsonIgnore]
    // Navigation
    public Tool? Tool { get; set; }
}