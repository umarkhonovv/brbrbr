namespace Darian.Service.Domain.Settings;

public class RequestUris
{
    public string BaseUri { get; set; } = default!;

    public string GetByEmployeeCode { get; set; } = default!;
    
    public string GetById { get; set; } = default!;
    
    public string GetWarehouses { get; set; } = default!;
}