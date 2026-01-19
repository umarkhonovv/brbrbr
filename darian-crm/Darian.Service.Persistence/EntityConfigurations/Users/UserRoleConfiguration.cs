using Darian.Service.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Users;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(100);

        builder.HasData(
            new UserRole { Id = 1, Name = "Администратор" },
            new UserRole { Id = 2, Name = "Диспетчер" },
            new UserRole { Id = 3, Name = "Менеджер" },
            new UserRole { Id = 4, Name = "CallCenter" },
            new UserRole { Id = 5, Name = "Technician" },
            new UserRole { Id = 6, Name = "Оператор" },
            new UserRole { Id = 7, Name = "Бренд-менеджер" },
            new UserRole { Id = 8, Name = "Установщик" },
            new UserRole { Id = 9, Name = "Мастер" },
            new UserRole { Id = 10, Name = "Завсклад" }
        );
    }
}