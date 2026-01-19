using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Domain.Common.Entities;

public abstract class SoftDeletedEntity : Entity, ISoftDeletedEntity
{
    public bool IsCanceled { get; set; }
    
    public DateTimeOffset? CanceledTime { get; set; }

    public int? CanceledById { get; set; }
    public User? CanceledBy { get; set; }
}