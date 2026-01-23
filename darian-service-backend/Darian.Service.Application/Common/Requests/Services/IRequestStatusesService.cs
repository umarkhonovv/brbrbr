using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Application.Common.Requests.Services;

public interface IRequestStatusesService
{
    Task<RequestStatus?> GetByIdAsync(int id, CancellationToken cancellation);
}