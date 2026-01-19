using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Application.Common.Requests.Services;

public interface IRequestTypesService
{
    Task<RequestType?> GetByIdAsync(int id, CancellationToken cancellation);
}