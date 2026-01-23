namespace Darian.Service.Domain.Notifications;

public class Notification
{
    public string Url { get; set; } = default!;

    public string AppId { get; set; } = default!;

    public string RestApiKey { get; set; } = default!;
}