using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.Commons;

public class Branch : AuditableEntity
{
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int RegionId { get; set; }

    public Region Region { get; set; } = null!;

    public string Manager { get; set; } = null!;

    public ICollection<Client> Clients { get; set; } = [];

    public ICollection<Worker> Workers { get; set; } = [];

    public ICollection<User> Users { get; set; } = [];

    public ICollection<ClientRequest> Requests { get; set; } = [];

    public ICollection<Warehouse> Warehouses { get; set; } = [];
}