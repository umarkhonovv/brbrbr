using Darian.Service.Domain.Entities.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Workers;

public class WorkerGroupConfiguration : IEntityTypeConfiguration<WorkerGroup>
{
    public void Configure(EntityTypeBuilder<WorkerGroup> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(g => g.Name).IsRequired().HasMaxLength(100);

        builder.HasData(
            new WorkerGroup { Id = 1, Name = "Мастер" },
            new WorkerGroup { Id = 2, Name = "Аутсорс" },
            new WorkerGroup { Id = 3, Name = "Менеджер" });
        
        
    }
}