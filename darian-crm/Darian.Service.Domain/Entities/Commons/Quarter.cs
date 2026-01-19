using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Commons;

public class Quarter : Entity
{
    public int DistrictId { get; set; }
    public string? Name { get; set; }

    public District District { get; set; } = null!;
}