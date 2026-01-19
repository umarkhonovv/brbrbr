using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Tools.Queries;

public class GetToolsQuery(ToolFilterModel filter) : IQuery<List<ToolGetDto>>
{
    public ToolFilterModel Filter { get; set; } = filter;
}