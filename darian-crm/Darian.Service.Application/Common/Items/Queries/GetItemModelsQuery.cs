using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Items.Queries;

public class GetItemModelsQuery(int brandId, string? name = default) : IQuery<List<CommonDto>>
{
    public int BrandId { get; set; } = brandId;
    public string? Name { get; set; } = name;
}