using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Clients;

public class ClientGroup : Entity
{
    public string Name { get; set; } = null!;
    
    public ICollection<Client> Clients { get; set; } = new List<Client>();

}