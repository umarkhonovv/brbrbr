using System.Linq.Expressions;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Application.Common.Requests.Services;

public interface IRequestsService
{
    IQueryable<ClientRequest?> GetAsync(Expression<Func<ClientRequest, bool>>? predicate);

    Task<ClientRequest?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ClientRequest?> CreateAsync(ClientRequest request, CancellationToken cancellationToken);

    Task<ClientRequest> UpdateAsync(ClientRequest request, CancellationToken cancellationToken);

    Task<ClientRequest?> DeleteAsync(ClientRequest request, CancellationToken cancellationToken);

    Task<ClientRequest?> DeleteByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> UpdateStatusAsync(UpdateRequestStatusDto updateRequestStatusDto, CancellationToken cancellationToken);
}