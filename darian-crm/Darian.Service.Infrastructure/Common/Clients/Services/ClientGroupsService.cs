using System.Linq.Expressions;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Clients.Services;

public class ClientGroupsService(IEntityRepositoryBase<ClientGroup, ApplicationDbContext> repository) : IClientGroupsService
{
    public IQueryable<ClientGroup?> GetAsync(Expression<Func<ClientGroup, bool>>? predicate)
    {
        var query = repository.Get(predicate, asNoTracking: true);
        return query;
    }

    public async Task<ClientGroup?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, asNoTracking: true, cancellationToken);
    }

    public async Task<ClientGroup?> CreateAsync(ClientGroup clientGroup, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(clientGroup, saveChanges: true, cancellationToken);
    }

    public async Task<ClientGroup> UpdateAsync(ClientGroup clientGroup, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(clientGroup, saveChanges: true, cancellationToken);
    }

    public async Task<ClientGroup?> DeleteAsync(ClientGroup clientGroup, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(clientGroup, saveChanges: true, cancellationToken);
    }

    public async Task<ClientGroup?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, saveChanges: true, cancellationToken);
    }
}