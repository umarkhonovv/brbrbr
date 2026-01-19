using Newtonsoft.Json;

namespace Darian.Service.Api.Helpers;

public class ErrorResponse
{
    [JsonProperty("error")]
    public ErrorResponseDetail Error { get; set; } = null!;
}

public class ErrorResponseDetail
{
    [JsonProperty("code")]
    public string? Code { get; set; }
    
    [JsonProperty("message")]
    public string? Message { get; set; }
}