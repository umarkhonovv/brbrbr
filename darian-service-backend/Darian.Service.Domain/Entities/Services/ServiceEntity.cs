using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Domain.Entities.Services;

public class ServiceEntity : AuditableEntity
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;

    public decimal? Price { get; set; }

    public int ServiceTypeId { get; set; }
    public ServiceType ServiceType { get; set; } = null!;

    public int ServiceGroupId { get; set; }
    public ServiceGroup ServiceGroup { get; set; } = null!;

    public ICollection<ClientRequest> Requests { get; set; } = [];
}