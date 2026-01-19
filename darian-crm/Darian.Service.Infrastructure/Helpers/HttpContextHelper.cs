using Microsoft.AspNetCore.Http;

namespace Darian.Service.Infrastructure.Helpers;

public static class HttpContextHelper
{
    private static long _tempEmployeeId;
    public static IHttpContextAccessor Accessor { get; set; }
    public static HttpContext HttpContext => Accessor.HttpContext;

    public static IHeaderDictionary ResponseHeaders => HttpContext.Response.Headers;

    public static int? SalesPersonCode => int.TryParse(HttpContext.User?.FindFirst("SalesPersonCode")?.Value, out var code) ? code : null;

    //public static string? WarehouseCode => HttpContext.User?.FindFirst("WarehouseCode")?.Value;

    public static int? EmployeeId => int.TryParse(HttpContext.User?.FindFirst("EmployeeId")?.Value, out var code) ? code : null;

    public static string? JobTitle => HttpContext.User?.FindFirst("JobTitle")?.Value;
    
    //WorkerId
    
    public static int? WorkerId => int.TryParse(HttpContext.User?.FindFirst("WorkerId")?.Value, out var code) ? code : null;
}