using Darian.Service.Domain.Entities.Services;

namespace Darian.Service.Application.Common.Services.Service;

public interface IServiceTypesService
{
    Task<ServiceType?> GetByIdAsync(int id, CancellationToken cancellationToken);
}