namespace Darian.Service.Application.DTOs.Requests;

public class RequestWarningGetDto
{
    public string Uzbek { get; set; } = "Ushbu ishchi kassa xizmatiga ulanmagan.";
    public string English { get; set; } = "This worker is not connected to the cash service.";
    public string Russian { get; set; } = "Этот работник не подключен к кассовому сервису.";
}