using Darian.Service.Application.DTOs.Areas;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Regions.Queries;

public class GetRegionsQuery(string? name) : IQuery<List<RegionsGetDto>>
{
    public string? Name { get; set; } = name;
}