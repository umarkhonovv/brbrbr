using Darian.Service.Application.Common.Notifications;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Darian.Service.Infrastructure.BackgroundServices;

public class TaskRemainingBackgroundService(
    ILogger<NotificationBackgroundService> logger,
    IServiceProvider provider
    ) : BackgroundService
{
    protected async override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = provider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var notificationService = scope.ServiceProvider.GetRequiredService<IPushNotificationService>();

                var now = DateTimeOffset.UtcNow;

                var tasks = await dbContext.Tasks
                    .Where(entity => !entity.IsNotified && entity.NotifyAt != null && entity.NotifyAt <= DateTimeOffset.UtcNow)
                    .ToListAsync(stoppingToken);

                foreach (var task in tasks)
                {
                    logger.LogInformation($"Task with ID '{task.Id}' is notified now.");

                    task.IsNotified = true;
                    await notificationService.TaskNotificationAtAsync(task, stoppingToken);
                }

                if (tasks.Any())
                    await dbContext.SaveChangesAsync(stoppingToken);

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
