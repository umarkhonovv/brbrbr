using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Application.Common.WriteOffs.Services;

public interface IWriteOffStatusesService
{
    IQueryable<WriteOffStatus> GetStatuses(Expression<Func<WriteOffStatus, bool>>? predicate = null);

    Task<WriteOffStatus?> GetStatusByIdAsync(int id, CancellationToken cancellationToken);

    Task<WriteOffStatus?> CreateStatusAsync(WriteOffStatus writeOffStatus, CancellationToken cancellationToken);

    Task<WriteOffStatus?> UpdateStatusAsync(WriteOffStatus writeOffStatus, CancellationToken cancellationToken);

    Task<bool> DeleteStatusByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> DeleteStatusAsync(WriteOffStatus writeOffStatus, CancellationToken cancellationToken);
}