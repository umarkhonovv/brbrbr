using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Models.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading.Channels;

namespace Darian.Service.Infrastructure.BackgroundServices;

public class NotificationBackgroundService(
    Channel<EmployeeNotification> employeeChannel,
    Channel<DevicesNotification> devicesChannel,
    ILogger<NotificationBackgroundService> logger,
    IServiceProvider provider
    ) : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var employeeTask = ProcessEmployeeNotifications(stoppingToken);
        var deviceTask = ProcessDeviceNotifications(stoppingToken);

        await Task.WhenAll(employeeTask, deviceTask);
    }

    private async Task ProcessEmployeeNotifications(CancellationToken cancellationToken)
    {
        await foreach (var notification in employeeChannel.Reader.ReadAllAsync(cancellationToken))
        {
            try
            {
                using var scope = provider.CreateScope();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                await notificationService.SendNotificationAsync(
                    notification,
                    cancellationToken
                    );

                logger.LogInformation("Employee notification sent successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error sending employee notification: {Message}", ex.Message);
            }
        }

        logger.LogWarning("Employee notification channel closed.");
    }

    private async Task ProcessDeviceNotifications(CancellationToken cancellationToken)
    {
        await foreach (var notification in devicesChannel.Reader.ReadAllAsync(cancellationToken))
        {
            try
            {
                using var scope = provider.CreateScope();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                await notificationService.SendNotificationAsync(
                    notification,
                    cancellationToken
                    );

                logger.LogInformation("Device notification sent successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error sending device notification: {Message}", ex.Message);
            }
        }

        logger.LogWarning("Device notification channel closed.");
    }
}
