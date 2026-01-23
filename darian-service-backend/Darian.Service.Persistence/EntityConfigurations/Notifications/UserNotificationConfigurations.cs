using Darian.Service.Domain.Entities.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Notifications;

public class UserNotificationConfigurations : IEntityTypeConfiguration<UserNotification>
{
    public void Configure(EntityTypeBuilder<UserNotification> builder)
    {

        builder.HasKey(un => un.Id);

        builder.Property(un => un.Id)
            .ValueGeneratedOnAdd();

        builder.HasIndex(un => un.MessageId).IsUnique();
        
        builder.Property(un => un.MessageId)
            .IsRequired()
            .HasMaxLength(450);
        
        //SeedData
        builder.HasData(
            new UserNotification
            {
                Id = 1,
                MessageId = "1",
                Title = "Welcome to Darian Service",
                Content = "Thank you for joining us! We are excited to have you on board.",
                DeviceId = "device-12345", // Example device ID, replace with actual device ID
                IsRead = false,
                CreatedTime = DateTime.UtcNow
            },
            new UserNotification
            {
                Id = 2,
                MessageId = "2",
                Title =  "New Feature Alert",
                Content = "Check out our latest feature that enhances your experience.",
                IsRead = false,
                DeviceId = "device-67890", // Example device ID, replace with actual device ID
                CreatedTime = DateTime.UtcNow
            },
            new UserNotification
            {
                Id = 3,
                MessageId = "3",
                Title = "Maintenance Notification",
                Content = "We will be undergoing maintenance on our servers from 2 AM to 4 AM UTC. Please plan accordingly.",
                IsRead = false,
                DeviceId = "device-54321", // Example device ID, replace with actual device ID
                CreatedTime = DateTime.UtcNow
            }
        );
        
    }
}