using Darian.Service.Application.DTOs.Notification;
using Darian.Service.Application.Models.Notifications;
using Darian.Service.Domain.Identity;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Darian.Service.Application.Common.Notifications;

public interface INotificationService
{
    Task<bool> SendNotificationAsync(EmployeeNotification notification, CancellationToken cancellationToken = default);

    Task<bool> SendNotificationAsync(DevicesNotification notification, CancellationToken cancellationToken = default);

    Task<bool> SendNotificationAsync(string title, string message, long employeeId, CancellationToken cancellationToken = default);

    Task<bool> SendNotificationAsync(string title, string message, List<UserDevice> userDevices, CancellationToken cancellationToken = default);

    Task SendTelegramBotNotificationAsync(long telegramId, string message, CancellationToken cancellationToken = default);

    Task SendTelegramBotNotificationWithReplyMarkupQueryAsync(long telegramId, int? messageThreadId, string message, IReplyMarkup replyMarkup,
        CancellationToken cancellationToken = default);

    Task SendFileToUserByTelegramAsync(InputFile file, string message, long chatId, CancellationToken cancellationToken,
        InlineKeyboardMarkup? inlineKeyboardMarkup = default);

    Task<bool> SendCustomNotificationAsync(string title, string message, string deviceId, CancellationToken cancellationToken = default);

    //Store sent notification
    //public Task StoreSentNotificationAsync(string title, string message, string deviceId, CancellationToken cancellationToken = default);

    Task<List<UserNotificationDto>> GetMessagesAsync(string? deviceId, CancellationToken cancellationToken = default);

    //MarkAs read
    Task MarkAsReadAsync(string messageId, CancellationToken cancellationToken = default);
}