using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Application.Common.Workers.Service;

public interface IWorkersService
{
    IQueryable<Worker> Get(Expression<Func<Worker, bool>>? predicate);

    Task<Worker?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Worker?> CreateAsync(Worker worker, CancellationToken cancellationToken);

    Task<Worker?> UpdateAsync(Worker worker, CancellationToken cancellationToken);

    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}