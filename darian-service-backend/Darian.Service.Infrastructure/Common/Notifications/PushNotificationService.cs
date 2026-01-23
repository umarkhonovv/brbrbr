using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Models.Notifications;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Tasks;
using Darian.Service.Domain.Settings;
using Darian.Service.Infrastructure.Helpers;
using Microsoft.Extensions.Options;
using System.Threading.Channels;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Darian.Service.Infrastructure.Common.Notifications;

public class PushNotificationService(
    Channel<EmployeeNotification> employeeNotificationQueue,
    IOptions<InventoryBotSettings> botSettings,
    ITelegramBotClient botClient
    //Channel<DevicesNotification> devicesNotificationQueue
    //ApplicationDbContext dbContext
    ) : IPushNotificationService
{
    private readonly InventoryBotSettings _botSettings = botSettings.Value;
    private readonly ITelegramBotClient _botClient = botClient;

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
        };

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

        try
        {
            // 2. Xabar matni
            var line = transfer.Lines?.FirstOrDefault();
            var item = line?.Item;
            var typeOfGood = item?.TypeOfGood ?? "";
            var modelName = item?.ItemModel?.Name ?? item?.Model ?? "";
            var productInfo = item != null ? $"{item.TypeOfGood} {item.Brand?.Name} {item.Group?.Name} {modelName}".Trim() : "Ma'lumot topilmadi";
            var creatorName = transfer.Worker?.Name
                  ?? transfer.CreatedBy?.UserName
                  ?? "Noma'lum";

            var botMessage = $"""
        📦 <b>Zayavka #{transfer.Id}</b>
        📦 <b>Mahsulot:</b> {productInfo}
        👤 <b>Yaratuvchi:</b> {creatorName}
        👨‍🔧 <b>Master:</b> {transfer.Receiver?.Name ?? "Noma'lum"}
        📞 <b>Tel:</b> {transfer.Receiver?.PhoneNumber ?? "Noma'lum"}
        🛡 <b>Garantiya:</b> {transfer.Warranty ?? "Yo'q"}
        📝 <b>Tavsif:</b> {transfer.Description ?? "Izoh qoldirilmagan"}";
        """;

            // 3. Assetlarni yig'ish
            var mediaGroup = new List<IAlbumInputMedia>();
            var streams = new List<Stream>();

            if (transfer.Assets != null && transfer.Assets.Any())
            {
                // Maksimal 10 ta rasm bilan cheklaymiz
                foreach (var asset in transfer.Assets.Take(10))
                {
                    if (string.IsNullOrWhiteSpace(asset.Path)) continue;

                    // Yo'lni tozalash
                    var cleanPath = asset.Path.Replace('\\', '/').TrimStart('/');
                    var fullPath = Path.GetFullPath(Path.Combine(EnvironmentHelper.WebRootPath, cleanPath));

                    if (System.IO.File.Exists(fullPath))
                    {
                        try
                        {
                            // FileShare.Read serverda juda muhim
                            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                            streams.Add(stream);

                            var media = new InputMediaPhoto(InputFile.FromStream(stream, Path.GetFileName(fullPath)));

                            if (mediaGroup.Count == 0)
                            {
                                media.Caption = botMessage;
                                media.ParseMode = ParseMode.Html;
                            }

                            mediaGroup.Add(media);
                        }
                        catch (Exception ex)
                        {
                            // Faylni o'qib bo'lmadi, log yozamiz va davom etamiz
                            Console.WriteLine($"Error reading file: {ex.Message}");
                        }
                    }
                }
            }


            // 4. Yuborish
            if (mediaGroup.Any())
            {
                await _botClient.SendMediaGroupAsync(
                    chatId: _botSettings.GroupId,
                    media: mediaGroup,
                    cancellationToken: cancellationToken);
            }
            else
            {
                await _botClient.SendTextMessageAsync(
                    chatId: _botSettings.GroupId,
                    text: botMessage,
                    parseMode: ParseMode.Html,
                    cancellationToken: cancellationToken);
            }

            // 5. Streamlarni yopish
            foreach (var s in streams) await s.DisposeAsync();
        }
        catch (Exception ex)
        {

        }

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
