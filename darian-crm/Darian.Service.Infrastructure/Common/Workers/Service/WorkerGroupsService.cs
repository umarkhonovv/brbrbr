using System.Linq.Expressions;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Workers.Service;

public class WorkerGroupsService(IEntityRepositoryBase<WorkerGroup, ApplicationDbContext> repository) : IWorkerGroupsService
{
    public IQueryable<WorkerGroup?> Get(Expression<Func<WorkerGroup, bool>>? predicate = null)
    {
        return repository.Get(predicate ?? (x => true));
    }

    public async Task<WorkerGroup?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }
}