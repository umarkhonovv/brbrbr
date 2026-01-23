using System.Linq.Expressions;
using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Requests.Services;

public class RequestsService(IEntityRepositoryBase<ClientRequest, ApplicationDbContext> repository, ApplicationDbContext dbContext) : IRequestsService
{
    public IQueryable<ClientRequest?> GetAsync(Expression<Func<ClientRequest, bool>>? predicate)
    {
        var query = dbContext.ClientRequests
            .Include(x => x.Client)
            .Include(x => x.ServiceEntity)
            .Include(x => x.ServiceEntity.ServiceType)
            .Include(x => x.Worker)
            .Include(x => x.RequestStatus)
            .Include(x => x.RequestType)
            .Include(x => x.Branch)
            .Where(predicate ?? (r => true));
        
        return query;
    }

    public async Task<ClientRequest?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, asNoTracking: true, cancellationToken);
    }

    public async Task<ClientRequest?> CreateAsync(ClientRequest request, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(request, saveChanges: true, cancellationToken);
    }

    public Task<ClientRequest> UpdateAsync(ClientRequest request, CancellationToken cancellationToken)
    {
        return repository.UpdateAsync(request, saveChanges: true, cancellationToken);
    }

    public Task<ClientRequest?> DeleteAsync(ClientRequest request, CancellationToken cancellationToken)
    {
        return repository.DeleteAsync(request, saveChanges: true, cancellationToken);
    }

    public Task<ClientRequest?> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        return repository.DeleteByIdAsync(id, saveChanges: true, cancellationToken);
    }

    public async Task<bool> UpdateStatusAsync(UpdateRequestStatusDto updateRequestStatusDto, CancellationToken cancellationToken)
    {
        var result = await dbContext.ClientRequests
            .Where(r => r.Id == updateRequestStatusDto.RequestId)
            .ExecuteUpdateAsync(r => r.SetProperty(x => x.RequestStatusId, updateRequestStatusDto.StatusId), cancellationToken);
        
        return result > 0;
    }
}