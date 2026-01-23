using Darian.Service.Application.DTOs.Areas;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Regions.Queries;

public class GetVillagesQuery(int districtId, string? name) : IQuery<List<VillagesGetDto>>
{
    public string? Name { get; set; } = name;


    public int DistrictId { get; set; } = districtId;
}