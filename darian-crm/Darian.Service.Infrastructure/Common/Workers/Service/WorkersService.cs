using System.Linq.Expressions;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Workers.Service;

public class WorkersService(IEntityRepositoryBase<Worker, ApplicationDbContext> repository, ApplicationDbContext applicationDbContext)
    : IWorkersService
{
    public IQueryable<Worker> Get(Expression<Func<Worker, bool>>? predicate)
    {
        return applicationDbContext.Workers.Include(x => x.Branch).Include(x => x.Group).Where(predicate ?? (x => true));
    }

    public async Task<Worker?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<Worker?> CreateAsync(Worker worker, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(worker, cancellationToken: cancellationToken);
    }

    public async Task<Worker?> UpdateAsync(Worker worker, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(worker, cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken) is not null;
    }
}