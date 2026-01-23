using Darian.Service.Domain.Entities.InventoryTransfers;
using System.Linq.Expressions;

namespace Darian.Service.Application.Common.InventoryTransferStatuses.Services;

public interface IInventoryTransferStatusService
{
    IQueryable<InventoryTransferStatus?> Get(Expression<Func<InventoryTransferStatus, bool>>? predicate);

    Task<InventoryTransferStatus?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<InventoryTransferStatus?> CreateAsync(InventoryTransferStatus status, CancellationToken cancellationToken);

    Task<InventoryTransferStatus> UpdateAsync(InventoryTransferStatus status, CancellationToken cancellationToken);

    Task<InventoryTransferStatus?> DeleteAsync(InventoryTransferStatus status, CancellationToken cancellationToken);

    Task<InventoryTransferStatus?> DeleteByIdAsync(int id, CancellationToken cancellationToken);
}