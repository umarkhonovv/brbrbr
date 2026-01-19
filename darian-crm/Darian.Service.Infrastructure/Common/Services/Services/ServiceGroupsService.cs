using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.Services.Services;

public class ServiceGroupsService(IEntityRepositoryBase<ServiceGroup, ApplicationDbContext> repository) : IServiceGroupsService
{
    public async Task<ServiceGroup?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var serviceGroup = await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
        return serviceGroup;
    }
}