using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Workers.Queries;

public class GetWorkersQuery(WorkersFilterModel filterModel) : IQuery<WorkerGetDto>
{
    public WorkersFilterModel FilterModel { get; set; } = filterModel;
}