using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Tasks;

namespace Darian.Service.Application.Common.Notifications;

public interface IPushNotificationService
{
    public Task RequestNotificationAsync(ClientRequest request, CancellationToken cancellationToken = default);

    public Task InventoryNotificationAsync(InventoryTransfer transfer, CancellationToken cancellationToken = default);

    public Task TaskNotificationAsync(TaskEntity task, CancellationToken cancellationToken = default);

    public Task TaskNotificationAtAsync(TaskEntity task, CancellationToken cancellationToken = default);
}
