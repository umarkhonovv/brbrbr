using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Services.Services;

public class ServiceTypesService(IEntityRepositoryBase<ServiceType, ApplicationDbContext> repository) : IServiceTypesService
{
    public async Task<ServiceType?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }
}