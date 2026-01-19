using Darian.Service.Domain.Common.Entities;
using Newtonsoft.Json;

namespace Darian.Service.Domain.Entities.Specifications;

public class SpecificationAsset : Entity
{
    public string Key { get; set; } = null!;

    public int SpecificationId { get; set; }

    [JsonIgnore] 
    public Specification? Specification { get; set; }
}