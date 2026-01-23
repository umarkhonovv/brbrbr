using System.Linq.Expressions;
using Darian.Service.Application.Common.Clients.Services;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Clients.Services;

public class ClientsService(IEntityRepositoryBase<Client, ApplicationDbContext> repository, ApplicationDbContext applicationDbContext)
    : IClientsService
{
    public IQueryable<Client?> Get(Expression<Func<Client, bool>>? predicate, ClientsFilterModel clientsFilterModel)
    {
        var query = applicationDbContext.Clients
            .Include(x => x.Group)
            .Where(predicate ?? (c => true));

        if (!string.IsNullOrWhiteSpace(clientsFilterModel.Keyword))
        {
            var keyword = clientsFilterModel.Keyword;
            query = query.Where(c =>
                c.CardName.ToLower().Contains(keyword.ToLower()) ||
                c.CardCode.ToLower().Contains(keyword.ToLower()) ||
                c.PhoneNumber.ToLower().Contains(keyword.ToLower()));
        }

        if (clientsFilterModel.GroupId is not null)
            query = query.Where(c => c.GroupId == clientsFilterModel.GroupId);

        if (!string.IsNullOrWhiteSpace(clientsFilterModel.CardCode))
            query = query.Where(c => c.CardCode.ToLower().Contains(clientsFilterModel.CardCode.ToLower()));

        if (!string.IsNullOrWhiteSpace(clientsFilterModel.CardName))
            query = query.Where(c => c.CardName.ToLower().Contains(clientsFilterModel.CardName.ToLower()));

        if (clientsFilterModel.CardType != null)
            query = query.Where(c => c.CardType == clientsFilterModel.CardType);
        
        if (!string.IsNullOrWhiteSpace(clientsFilterModel.PhoneNumber))
            query = query.Where(c => c.PhoneNumber.ToLower().Contains(clientsFilterModel.PhoneNumber.ToLower()) ||
                                     c.PhoneNumber2.ToLower().Contains(clientsFilterModel.PhoneNumber.ToLower()) ||
                                     c.PhoneNumber3.ToLower().Contains(clientsFilterModel.PhoneNumber.ToLower()) ||
                                     c.PhoneNumber1.ToLower().Contains(clientsFilterModel.PhoneNumber.ToLower()));


        return query
            .OrderByDescending(c => c.CardCode)
            .Skip(clientsFilterModel.PageSize * clientsFilterModel.Skip)
            .Take(clientsFilterModel.PageSize);
    }

    public async Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, asNoTracking: true, cancellationToken);
    }

    public async Task<Client?> CreateAsync(Client client, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(client, saveChanges: true, cancellationToken);
    }

    public async Task<Client> UpdateAsync(Client client, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(client, saveChanges: true, cancellationToken);
    }

    public async Task<Client?> DeleteAsync(Client client, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(client.Id, saveChanges: true, cancellationToken);
    }

    public IQueryable<Client> Get() => repository.Get()!;        
}