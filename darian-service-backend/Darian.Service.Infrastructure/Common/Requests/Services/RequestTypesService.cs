using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Requests.Services;

public class RequestTypesService(IEntityRepositoryBase<RequestType, ApplicationDbContext> repository) : IRequestTypesService
{
    public async Task<RequestType?> GetByIdAsync(int id, CancellationToken cancellation)
    {
        return await repository.GetByIdAsync(id, true, cancellation);
    }
}