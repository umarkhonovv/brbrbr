using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Models.Notifications;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Tasks;
using System.Threading.Channels;

namespace Darian.Service.Infrastructure.Common.Notifications;

public class PushNotificationService(
    Channel<EmployeeNotification> employeeNotificationQueue
    //Channel<DevicesNotification> devicesNotificationQueue
    //ApplicationDbContext dbContext
    ) : IPushNotificationService
{
    public async Task RequestNotificationAsync(ClientRequest request, CancellationToken cancellationToken = default)
    {
        var employeeId = request.Worker.UserId ?? default;

        var title = "New request";
        var message = $"A request with DocNum {request.Id} has been assigned to you. You must complete the task by {request.DueDate}.";

        var titleUz = "Yangi murojat";
        var messageUz = $"Sizga DocNum {request.Id} raqamlik murojaat biriktirildi. Vazifani {request.DueDate}-gacha bitirishingiz kerak";

        var titleRu = "Новое обращение";
        var messageRu = $"Вам назначено обращение с номером DocNum {request.Id}. Необходимо завершить задачу до {request.DueDate}.";

        var devicesNotification = new EmployeeNotification
        {
            EmployeeId = employeeId,
            Title = title,
            Message = message,
            MessageRu = messageRu,
            TitleRu = titleRu,
            TitleUz = titleUz,
            MessageUz = messageUz,
        }; ;

        await employeeNotificationQueue.Writer.WriteAsync(devicesNotification);
    }

    public async Task InventoryNotificationAsync(InventoryTransfer transfer, CancellationToken cancellationToken = default)
    {
        var employeeId = transfer.Worker?.UserId ?? default;

        var title = "New inventory request";
        var message = $"You have been assigned a new transfer request.";

        var titleUz = "Yangi mahsulot so'rovi";
        var messageUz = $"Siz uchun mahsulot o‘tkazish so‘rovi yaratildi.";

        var titleRu = "Новый запрос на перемещение товара";
        var messageRu = $"Для вас создан запрос на перемещение товара..";

        var employeeNotification = new EmployeeNotification
        {
            EmployeeId = employeeId,
            Title = title,
            Message = message,
            TitleUz = titleUz,
            MessageUz = messageUz,
            TitleRu = titleRu,
            MessageRu = messageRu,
        };

        await employeeNotificationQueue.Writer.WriteAsync(employeeNotification);
    }

    public async Task TaskNotificationAsync(TaskEntity task, CancellationToken cancellationToken = default)
    {
        var employeeId = task.AssignedToId;

        var title = "New task";
        var message = $"You have been assigned a new task.";

        var titleUz = "Yangi vazifa";
        var messageUz = $"Sizga yangi vazifa biriktirildi.";

        var titleRu = "Новая задача";
        var messageRu = "Вам назначена новая задача.";

        var employeeNotification = new EmployeeNotification
        {
            EmployeeId = employeeId,
            Title = title,
            Message = message,
            TitleUz = titleUz,
            MessageUz = messageUz,
            TitleRu = titleRu,
            MessageRu = messageRu,
        };

        await employeeNotificationQueue.Writer.WriteAsync(employeeNotification);
    }

    public async Task TaskNotificationAtAsync(TaskEntity task, CancellationToken cancellationToken = default)
    {
        var employeeId = task.AssignedToId;
        var remaining = task.DeadlineAt.ToUniversalTime() - DateTimeOffset.UtcNow;
        var hours = (int)Math.Ceiling(remaining.TotalHours);

        var title = $"There are {hours} hours left until your task deadline";
        var message = task.Title;

        var titleUz = $"Sizdagi vazifa muddati yakunlanishigacha {hours} soat qoldi";
        var messageUz = task.Title;

        var titleRu = $"До дедлайна по вашей задаче осталось {hours} часов";
        var messageRu = task.Title;

        var employeeNotification = new EmployeeNotification
        {
            EmployeeId = employeeId,
            Title = title,
            Message = message,
            TitleUz = titleUz,
            MessageUz = messageUz,
            TitleRu = titleRu,
            MessageRu = messageRu,
        };

        await employeeNotificationQueue.Writer.WriteAsync(employeeNotification);
    }
}
