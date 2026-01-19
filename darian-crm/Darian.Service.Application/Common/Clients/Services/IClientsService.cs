using System.Linq.Expressions;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Clients;

namespace Darian.Service.Application.Common.Clients.Services;

public interface IClientsService
{
    IQueryable<Client> Get();

    IQueryable<Client?> Get(Expression<Func<Client, bool>>? predicate, ClientsFilterModel filterModel);

    Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<Client?> CreateAsync(Client client, CancellationToken cancellationToken); 
    
    Task<Client> UpdateAsync(Client client, CancellationToken cancellationToken);
    
    Task<Client?> DeleteAsync(Client client, CancellationToken cancellationToken);
}