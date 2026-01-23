namespace Darian.Service.Application.Models.Notifications;

public class EmployeeNotification
{
    public int EmployeeId { get; set; }
    public string Title { get; set; } = default!;
    public string Message { get; set; } = default!;
    public string TitleUz { get; set; } = default!;
    public string MessageUz { get; set; } = default!;
    public string TitleRu { get; set; } = default!;
    public string MessageRu { get; set; } = default!;
}
