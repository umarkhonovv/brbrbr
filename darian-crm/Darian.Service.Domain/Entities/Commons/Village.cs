using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;

namespace Darian.Service.Domain.Entities.Commons;

public class Village : Entity
{
    public long? SoatoId { get; set; }
    public int DistrictId { get; set; }
    public string? NameUz { get; set; }
    public string? NameOz { get; set; }
    public string? NameRu { get; set; }

    public District District { get; set; } = null!;
    
    public ICollection<Client> Clients { get; set; } = new List<Client>();

}