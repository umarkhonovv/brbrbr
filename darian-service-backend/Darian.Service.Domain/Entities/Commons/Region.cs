using System.ComponentModel.DataAnnotations.Schema;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;

namespace Darian.Service.Domain.Entities.Commons;

[Table("regions")]
public class Region : Entity
{
    public int? SoatoId { get; set; }
    public string? NameUz { get; set; }
    public string? NameOz { get; set; }
    public string? NameRu { get; set; }

    public string? RegionCarNumber { get; set; }

    public ICollection<Branch> Branches { get; set; } = new List<Branch>();

    public ICollection<District> Districts { get; set; } = new List<District>();
    
    public ICollection<Client> Clients { get; set; } = new List<Client>();
}