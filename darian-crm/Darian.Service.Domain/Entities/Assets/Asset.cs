using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Assets;

public class Asset : Entity
{
    public string? Title { get; set; }

    public string Key { get; set; } = null!;

    public string Path { get; set; } = null!;

    public string? Extension { get; set; }
    
    public bool IsRequired { get; set; }

    public DateTime CreatedAt { get; set; }
}
