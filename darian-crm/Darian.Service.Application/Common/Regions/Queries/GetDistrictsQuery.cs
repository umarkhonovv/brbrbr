using Darian.Service.Application.DTOs.Areas;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Regions.Queries;

public class GetDistrictsQuery(int regionId, string? name) : IQuery<List<DistrictsGetDto>>
{
    public int RegionId { get; set; } = regionId;
    
    public string? Name { get; set; } = name;

}