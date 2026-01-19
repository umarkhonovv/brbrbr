using Darian.Service.Domain.Entities.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Services;

public class ServiceTypeConfiguration : IEntityTypeConfiguration<ServiceType>
{
    public void Configure(EntityTypeBuilder<ServiceType> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(st => st.Name).IsRequired().HasMaxLength(100);

        builder.HasData(new List<ServiceType>
        {
            new() { Id = 1, Name = "Ремонт" },
            new() { Id = 2, Name = "Установка" },
            new() { Id = 3, Name = "Обслуживания" }
        });
    }
}