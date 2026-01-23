using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Requests;

public class RequestStatus : Entity
{
    public string Name { get; set; } = null!;

    public ICollection<ClientRequest> Requests { get; set; } = new List<ClientRequest>();
}