using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Notifications;

public class UserNotification : AuditableEntity
{
    public string MessageId { get; set; } = null!;
    
    public string Title { get; set; } = null!;
    
    public string Content { get; set; } = null!;
    
    public string DeviceId { get; set; } = null!;
    
    public bool IsRead { get; set; } = false;
    
    public DateTime? ReadAt { get; set; } = null;
}