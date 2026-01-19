using Darian.Service.Domain.Entities.Writeoffs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.WriteOffs;

public class WriteOffStatusConfigurations : IEntityTypeConfiguration<WriteOffStatus>
{
    public void Configure(EntityTypeBuilder<WriteOffStatus> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
        
        builder.HasMany(w => w.WriteOffs)
            .WithOne(w => w.WriteOffStatus)
            .HasForeignKey(w => w.WriteOffStatusId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasData(
            new WriteOffStatus { Id = 1, Name = "Ожидает" },
            new WriteOffStatus { Id = 2, Name = "Подтверждено" },
            new WriteOffStatus { Id = 3, Name = "Отклонено" },
            new WriteOffStatus { Id = 4, Name = "Завершено" }
        );
    }
}