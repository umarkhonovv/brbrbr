using Newtonsoft.Json;

namespace Darian.Service.Domain.Settings;

public class Response<T>
{
    [JsonProperty("@odata.context")] public string ODataContext { get; set; }

    [JsonProperty("value")] public List<T>? Value { get; set; }
}