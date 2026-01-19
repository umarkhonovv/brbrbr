using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Tools;

namespace Darian.Service.Application.Common.Tools.Queries;

public class GetToolBrandsQuery(ToolBrandFilterModel filter) : IQuery<List<ToolBrandGetDto>>
{
    public ToolBrandFilterModel Filter { get; set; } = filter;
}