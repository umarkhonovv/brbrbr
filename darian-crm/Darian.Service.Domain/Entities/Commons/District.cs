using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;

namespace Darian.Service.Domain.Entities.Commons;

public class District : Entity
{
    public int RegionId { get; set; }
    public int? SoatoId { get; set; }
    public string? NameUz { get; set; }
    public string? NameOz { get; set; }
    public string? NameRu { get; set; }

    public Region Region { get; set; } = null!;
    public ICollection<Village> Villages { get; set; } = new List<Village>();
    public ICollection<Quarter> Quarters { get; set; } = new List<Quarter>();

    public ICollection<Client> Clients { get; set; } = new List<Client>();
}