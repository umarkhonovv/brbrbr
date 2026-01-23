namespace Darian.Service.Application.DTOs.Notification;

public class UserNotificationDto
{
    public string MessageId { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public string DeviceId { get; set; } = null!;

    public bool IsRead { get; set; } = false;

    public DateTime? ReadAt { get; set; } = null;
}