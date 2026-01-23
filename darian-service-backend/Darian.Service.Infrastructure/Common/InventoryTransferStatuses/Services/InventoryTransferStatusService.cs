using Darian.Service.Application.Common.InventoryTransferStatuses.Services;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories;
using Darian.Service.Persistence.Repositories.Interface;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.InventoryTransferStatuses.Services;

public class InventoryTransferStatusService(IEntityRepositoryBase<InventoryTransferStatus, ApplicationDbContext> repository)
    : IInventoryTransferStatusService
{
    public IQueryable<InventoryTransferStatus?> Get(Expression<Func<InventoryTransferStatus, bool>>? predicate) =>
        repository.Get(predicate);

    public Task<InventoryTransferStatus?> CreateAsync(InventoryTransferStatus status, CancellationToken cancellationToken) =>
        repository.CreateAsync(status, true, cancellationToken);

    public Task<InventoryTransferStatus?> DeleteAsync(InventoryTransferStatus status, CancellationToken cancellationToken) =>
        repository.DeleteAsync(status, true, cancellationToken);

    public Task<InventoryTransferStatus?> DeleteByIdAsync(int id, CancellationToken cancellationToken) =>
        repository.DeleteByIdAsync(id, true, cancellationToken);

    public Task<InventoryTransferStatus?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        repository.GetByIdAsync(id, cancellationToken: cancellationToken);

    public Task<InventoryTransferStatus> UpdateAsync(InventoryTransferStatus status, CancellationToken cancellationToken) =>
        repository.UpdateAsync(status, true, cancellationToken);
}