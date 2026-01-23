using Darian.Service.Domain.Entities.Services;

namespace Darian.Service.Application.Common.Services.Service;

public interface IServiceGroupsService
{
    Task<ServiceGroup?> GetByIdAsync(int id, CancellationToken cancellationToken);
}