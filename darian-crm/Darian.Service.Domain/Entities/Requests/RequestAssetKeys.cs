using Darian.Service.Domain.Common.Entities;
using Newtonsoft.Json;

namespace Darian.Service.Domain.Entities.Requests;

public class RequestAssetKeys : Entity
{
    public string Key { get; set; } = null!;
    
    // Foreign key
    public int? ClientRequestId { get; set; }

    [JsonIgnore]
    // Navigation
    public ClientRequest? ClientRequest { get; set; } = null!;
}