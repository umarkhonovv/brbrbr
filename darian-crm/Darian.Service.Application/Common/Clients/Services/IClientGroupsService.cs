using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Clients;

namespace Darian.Service.Application.Common.Clients.Services;

public interface IClientGroupsService
{
    IQueryable<ClientGroup?> GetAsync(Expression<Func<ClientGroup, bool>>? predicate);

    Task<ClientGroup?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ClientGroup?> CreateAsync(ClientGroup clientGroup, CancellationToken cancellationToken);

    Task<ClientGroup> UpdateAsync(ClientGroup clientGroup, CancellationToken cancellationToken);

    Task<ClientGroup?> DeleteAsync(ClientGroup clientGroup, CancellationToken cancellationToken);

    Task<ClientGroup?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}