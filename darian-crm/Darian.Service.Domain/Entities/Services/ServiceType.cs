using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Services;

public class ServiceType : Entity
{
    public string Name { get; set; } = null!;

    public ICollection<ServiceEntity> Services { get; set; } = new List<ServiceEntity>();
}