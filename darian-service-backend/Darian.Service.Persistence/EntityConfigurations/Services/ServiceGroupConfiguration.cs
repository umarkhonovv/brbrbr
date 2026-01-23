using Darian.Service.Domain.Entities.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Services;

public class ServiceGroupConfiguration : IEntityTypeConfiguration<ServiceGroup>
{
    public void Configure(EntityTypeBuilder<ServiceGroup> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(sg => sg.Name).IsRequired().HasMaxLength(100);

        builder.HasData(new List<ServiceGroup>
        {
            new() { Id = 1, Name = "Бытовая техника" },
            new() { Id = 2, Name = "Климатическая техника " },
            new() { Id = 3, Name = "Кухонная техника" }
        });
    }
}