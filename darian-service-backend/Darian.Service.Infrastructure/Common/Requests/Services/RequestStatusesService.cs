using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Requests.Services;

public class RequestStatusesService(IEntityRepositoryBase<RequestStatus, ApplicationDbContext> repository) : IRequestStatusesService
{
    public async Task<RequestStatus?> GetByIdAsync(int id, CancellationToken cancellation)
    {
        return await repository.GetByIdAsync(id, true, cancellation);
    }
}