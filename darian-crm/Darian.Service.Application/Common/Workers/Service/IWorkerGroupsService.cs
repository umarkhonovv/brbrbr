using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Application.Common.Workers.Service;

public interface IWorkerGroupsService
{
    IQueryable<WorkerGroup?> Get(Expression<Func<WorkerGroup, bool>>? predicate = null);

    Task<WorkerGroup?> GetByIdAsync(int id, CancellationToken cancellationToken);
}