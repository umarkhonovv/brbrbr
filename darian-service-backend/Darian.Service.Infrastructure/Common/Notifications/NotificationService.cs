using AutoMapper;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.DTOs.Notification;
using Darian.Service.Application.Models.Notifications;
using Darian.Service.Domain.Entities.Notifications;
using Darian.Service.Domain.Identity;
using Darian.Service.Domain.Notifications;
using Darian.Service.Domain.Settings;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Darian.Service.Infrastructure.Common.Notifications;

public class NotificationService(
    ApplicationDbContext applicationDbContext,
    IOptions<Notification> notificationSettings,
    IMapper mapper,
    IOptions<BotSettings> botSettings) : INotificationService
{
    public async Task<bool> SendNotificationAsync(EmployeeNotification notification, CancellationToken cancellationToken = default)
    {
        var user = await applicationDbContext.Set<UserDevice>()
            .Where(a => a.EmployeeId == notification.EmployeeId)
            .AsNoTracking()
            .ToListAsync(cancellationToken: cancellationToken);

        if (user.Count == 0)
            return false;

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", "Basic" + " " + notificationSettings.Value.RestApiKey);

        var payload = new
        {
            app_id = notificationSettings.Value.AppId,
            //include_player_ids = user.Select(a => a.DeviceId).ToList(),
            //target_channel = "login",
            include_aliases = new
            {
                external_id = user.Select(a => a.DeviceId).ToList()
            },
            target_channel = "push",
            
            data = new
            {
                en = ""
            },
            headings = new
            {
                en = notification.Title,
                uk = notification.TitleUz,
                ru = notification.TitleRu,
            },
            contents = new
            {
                en = notification.Message,
                uk = notification.MessageUz,
                ru = notification.MessageRu,
            }
        };

        var jsonPayload = JsonConvert.SerializeObject(payload);

        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(notificationSettings.Value.Url, content, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync(cancellationToken));

        var payloadResponse = await response.Content.ReadAsStringAsync(cancellationToken);
        var notificationResponse = JsonConvert.DeserializeObject<OneSignalNotificationResponse>(payloadResponse);

        //Store the notification response in the database

        foreach (var userDevice in user)
            await StoreSentNotificationAsync(notification.Title, notification.Message, userDevice.DeviceId, notificationResponse?.id ?? Guid.NewGuid().ToString(), cancellationToken);

        return true;
    }

    public async Task<bool> SendNotificationAsync(DevicesNotification notification, CancellationToken cancellationToken = default)
    {
        if (notification.Devices.Count == 0)
            return false;

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", "Basic" + " " + notificationSettings.Value.RestApiKey);

        var payload = new
        {
            app_id = notificationSettings.Value.AppId,
            include_aliases = new
            {
                external_id = notification.Devices.Select(a => a!.DeviceId).ToList()
            },
            /*
            include_player_ids = ,
            */
            target_channel = "push",
            data = new
            {
                en = ""
            },
            headings = new
            {
                en = notification.Title,
                uk = notification.TitleUz,
                ru = notification.TitleRu,
            },
            contents = new
            {
                en = notification.Message,
                uk = notification.MessageUz,
                ru = notification.MessageRu,
            }
        };

        var jsonPayload = JsonConvert.SerializeObject(payload);

        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(notificationSettings.Value.Url, content, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync(cancellationToken));


        var payloadResponse = await response.Content.ReadAsStringAsync(cancellationToken);
        var notificationResponse = JsonConvert.DeserializeObject<OneSignalNotificationResponse>(payloadResponse);

        //Store the notification response in the database

        foreach (var userDevice in notification.Devices)
            await StoreSentNotificationAsync(notification.Title, notification.Message, userDevice.DeviceId, notificationResponse?.id ?? Guid.NewGuid().ToString(), cancellationToken);

        return true;
    }

    public async Task<bool> SendNotificationAsync(string title, string message, long employeeId, CancellationToken cancellationToken = default)
    {
        var user = await applicationDbContext.Set<UserDevice>()
            .Where(a => a.EmployeeId == employeeId)
            .AsNoTracking()
            .ToListAsync(cancellationToken: cancellationToken);

        if (user.Count == 0)
            return false;

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", "Basic" + " " + notificationSettings.Value.RestApiKey);

        var payload = new
        {
            app_id = notificationSettings.Value.AppId,
            include_player_ids = user.Select(a => a.DeviceId).ToList(),
            target_channel = "login",

            data = new
            {
                en = ""
            },
            headings = new
            {
                en = title,
            },
            contents = new
            {
                en = message,
            }
        };

        var jsonPayload = JsonConvert.SerializeObject(payload);

        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(notificationSettings.Value.Url, content, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync(cancellationToken));

        var payloadResponse = await response.Content.ReadAsStringAsync(cancellationToken);
        var notificationResponse = JsonConvert.DeserializeObject<OneSignalNotificationResponse>(payloadResponse);

        //Store the notification response in the database

        foreach (var userDevice in user)
            await StoreSentNotificationAsync(title, message, userDevice.DeviceId, notificationResponse?.id ?? Guid.NewGuid().ToString(), cancellationToken);

        return true;
    }

    public async Task<bool> SendNotificationAsync(string title, string message, List<UserDevice> userDevices,
        CancellationToken cancellationToken = default)
    {
        if (userDevices.Count == 0)
            return false;

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", "Basic" + " " + notificationSettings.Value.RestApiKey);

        var payload = new
        {
            app_id = notificationSettings.Value.AppId,
            include_aliases = new
            {
                external_id = userDevices.Select(a => a!.DeviceId).ToList()
            },
            /*
            include_player_ids = ,
            */
            target_channel = "push",
            data = new
            {
                en = ""
            },
            headings = new
            {
                en = title
            },
            contents = new
            {
                en = message,
            }
        };

        var jsonPayload = JsonConvert.SerializeObject(payload);

        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(notificationSettings.Value.Url, content, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync(cancellationToken));


        var payloadResponse = await response.Content.ReadAsStringAsync(cancellationToken);
        var notificationResponse = JsonConvert.DeserializeObject<OneSignalNotificationResponse>(payloadResponse);

        //Store the notification response in the database

        foreach (var userDevice in userDevices)
            await StoreSentNotificationAsync(title, message, userDevice.DeviceId, notificationResponse?.id ?? Guid.NewGuid().ToString(), cancellationToken);


        return true;
    }


    public async Task<bool> SendCustomNotificationAsync(string title, string message, string deviceId, CancellationToken cancellationToken = default)
    {
        using var client = new HttpClient();

        client.DefaultRequestHeaders.Add("Authorization", "Basic" + " " + notificationSettings.Value.RestApiKey);

        var payload = new
        {
            app_id = notificationSettings.Value.AppId,
            include_aliases = new
            {
                external_id = deviceId
            },
            include_player_ids = new[] { deviceId },
            target_channel = "push",

            data = new
            {
                en = ""
            },
            headings = new
            {
                en = title
            },
            contents = new
            {
                en = message,
            }
        };

        var jsonPayload = JsonConvert.SerializeObject(payload);

        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(notificationSettings.Value.Url, content, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync(cancellationToken));

        var payloadResponse = await response.Content.ReadAsStringAsync(cancellationToken);
        var notificationResponse = JsonConvert.DeserializeObject<OneSignalNotificationResponse>(payloadResponse);

        //Store the notification response in the database

        await StoreSentNotificationAsync(title, message, deviceId, notificationResponse?.id ?? Guid.NewGuid().ToString(), cancellationToken);


        return true;
    }

    public async Task<List<UserNotificationDto>> GetMessagesAsync(string? deviceId, CancellationToken cancellationToken = default)
    {
        var query = applicationDbContext.Set<UserNotification>().AsQueryable();

        if (!string.IsNullOrEmpty(deviceId))
            query = query.Where(un => un.DeviceId == deviceId);

        var result = await query.OrderByDescending(un => un.CreatedTime)
            .ToListAsync(cancellationToken);

        return mapper.Map<List<UserNotificationDto>>(result);
    }

    private Task StoreSentNotificationAsync(string title, string message, string deviceId, string messageId, CancellationToken cancellationToken = default)
    {
        var userNotification = new UserNotification
        {
            Title = title,
            Content = message,
            DeviceId = deviceId,
            IsRead = false,
            MessageId = messageId,
            CreatedTime = DateTime.UtcNow
        };

        applicationDbContext.Set<UserNotification>().Add(userNotification);
        return applicationDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAsReadAsync(string messageId, CancellationToken cancellationToken = default)
    {
        var userNotification = await applicationDbContext.Set<UserNotification>()
            .FirstOrDefaultAsync(un => un.MessageId == messageId, cancellationToken);

        if (userNotification == null)
            return;

        userNotification.IsRead = true;
        userNotification.ReadAt = DateTime.UtcNow.AddHours(5);

        await applicationDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SendTelegramBotNotificationAsync(long telegramId, string message, CancellationToken cancellationToken = default)
    {
        var botToken = botSettings.Value.BotToken;
        var telegramBotClient = new TelegramBotClient(botToken);

        await telegramBotClient.SendTextMessageAsync(telegramId, message, cancellationToken: cancellationToken);
    }

    public async Task SendTelegramBotNotificationWithReplyMarkupQueryAsync(long telegramId, int? messageThreadId, string message, IReplyMarkup replyMarkup,
        CancellationToken cancellationToken = default)
    {
        var botToken = botSettings.Value.BotToken;
        var telegramBotClient = new TelegramBotClient(botToken);

        await telegramBotClient.SendTextMessageAsync(telegramId, message, messageThreadId: messageThreadId, replyMarkup: replyMarkup, cancellationToken: cancellationToken);
    }


    public async Task SendNotificationAsync(string title, string message, string role, CancellationToken cancellationToken)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Authorization", $"Basic {notificationSettings.Value.RestApiKey}");

        var requestData = new
        {
            app_id = notificationSettings.Value.AppId,
            headings = new { en = title },
            contents = new { en = message },
            filters = new object[]
            {
                new { field = "tag", key = "role", relation = "=", value = role }
            }
        };

        var jsonContent = JsonConvert.SerializeObject(requestData);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(notificationSettings.Value.Url, content, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task SendFileToUserByTelegramAsync(InputFile file, string message, long chatId, CancellationToken cancellationToken,
        InlineKeyboardMarkup? inlineKeyboardMarkup = null)
    {
        var client = new TelegramBotClient(botSettings.Value.BotToken);
        await client.SendDocumentAsync(chatId, file, caption: message, cancellationToken: cancellationToken);
        await client.SendTextMessageAsync(chatId, "Tasdiqlaysizmi?", replyMarkup: inlineKeyboardMarkup, cancellationToken: cancellationToken);
    }
}