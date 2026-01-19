using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Domain.Entities.Statistics;

namespace Darian.Service.Application.Common.Statistics;

public interface IStatisticsService
{
    Task<WorkerStat> GetWorkerStatAsync(GetWorkerStatisticsQuery query, CancellationToken cancellationToken);
}