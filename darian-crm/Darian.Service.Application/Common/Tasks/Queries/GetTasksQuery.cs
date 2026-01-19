using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Tasks.Queries;

public class GetTasksQuery(TaskFilterModel filter) : IQuery<IEnumerable<TaskGetDto>>
{
    public TaskFilterModel Filter { get; set; } = filter;
}
