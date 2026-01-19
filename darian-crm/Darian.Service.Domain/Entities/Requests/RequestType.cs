using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Requests;

public class RequestType : Entity
{
    public string Name { get; set; } = string.Empty;
    
    public ICollection<ClientRequest> Requests { get; set; } = new List<ClientRequest>();

}