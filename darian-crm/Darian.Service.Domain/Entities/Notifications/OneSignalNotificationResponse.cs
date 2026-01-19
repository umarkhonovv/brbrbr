namespace Darian.Service.Domain.Entities.Notifications;

public class OneSignalNotificationResponse
{
    public string id { get; set; } // This is OneSignal's notification ID
    public int recipients { get; set; }
    public bool? errors { get; set; }
}