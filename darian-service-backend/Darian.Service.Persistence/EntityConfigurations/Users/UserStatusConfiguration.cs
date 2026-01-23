using Darian.Service.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Users;

public class UserStatusConfiguration: IEntityTypeConfiguration<UserStatus>
{
    public void Configure(EntityTypeBuilder<UserStatus> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
        
        builder.HasData(
            new UserStatus { Id = 1, Name = "Активен" },
            new UserStatus { Id = 2, Name = "Неактивен" }
        );
    }
}