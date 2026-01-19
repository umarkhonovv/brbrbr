using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Tools.Queries;

public class GetToolLinesQuery(ToolLineFilterModel filter) : IQuery<List<ToolLineGetDto>>
{
    public ToolLineFilterModel Filter { get; set; } = filter;
}
