using Darian.Service.Application.Common.Statistics;
using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Domain.Entities.Statistics;
using Darian.Service.Infrastructure.Helpers;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Stats;

public class StatisticsService(ApplicationDbContext applicationDbContext) : IStatisticsService
{
    public async Task<WorkerStat> GetWorkerStatAsync(GetWorkerStatisticsQuery query, CancellationToken cancellationToken)
    {
        var workerId = HttpContextHelper.WorkerId;
        var isAdmin = workerId == -1;

        var inventoryTransfersQuery = applicationDbContext.InventoryTransfers
            .Where(x => query.IsCanceled == null || x.IsCanceled == query.IsCanceled);

        var clientRequestsQuery = applicationDbContext.ClientRequests
            .Where(x => query.IsCanceled == null || x.IsCanceled == query.IsCanceled && x.RequestStatusId != 6 && x.RequestStatusId != 8 && x.RequestStatusId != 7);

        var writeOffsQuery = applicationDbContext.WriteOffs
            .Where(x => query.IsCanceled == null || x.IsCanceled == query.IsCanceled);

        if (!isAdmin)
        {
            inventoryTransfersQuery = inventoryTransfersQuery.Where(x => x.WorkerId == workerId);
            clientRequestsQuery = clientRequestsQuery.Where(x => x.WorkerId == workerId);
            writeOffsQuery = writeOffsQuery.Where(x => x.WorkerId == workerId);
        }

        var inventoryTransfers = await inventoryTransfersQuery.CountAsync(cancellationToken);
        var requests = await clientRequestsQuery.CountAsync(cancellationToken);
        var writeOffs = await writeOffsQuery.CountAsync(cancellationToken);

        return new WorkerStat
        {
            InventoryTransfers = inventoryTransfers,
            Requests = requests,
            WriteOffs = writeOffs
        };
    }

}
