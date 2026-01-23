using Darian.Service.Domain.Entities.Writeoffs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.WriteOffs;

public class WriteOffsReasonConfiguration : IEntityTypeConfiguration<WriteOffReason>
{
    public void Configure(EntityTypeBuilder<WriteOffReason> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(100);
        
        
        //Writeoffs
        builder.HasMany(w => w.WriteOffs)
            .WithOne(w => w.WriteOffReason)
            .HasForeignKey(w => w.WriteOffReasonId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasData(
            new WriteOffReason { Id = 1, Name = "Повреждение при транспортировке" },
            new WriteOffReason { Id = 2, Name = "Заводской брак" },
            new WriteOffReason { Id = 3, Name = "Истечение срока годности" },
            new WriteOffReason { Id = 4, Name = "Повреждение упаковки" },
            new WriteOffReason { Id = 5, Name = "Механическое повреждение" },
            new WriteOffReason { Id = 6, Name = "Возврат от клиента" },
            new WriteOffReason { Id = 7, Name = "Повреждение при хранении" },
            new WriteOffReason { Id = 8, Name = "Повреждение электроники" },
            new WriteOffReason { Id = 9, Name = "Повреждение корпуса" },
            new WriteOffReason { Id = 10, Name = "Истечение гарантии" },
            new WriteOffReason { Id = 11, Name = "Повреждение при установке" },
            new WriteOffReason { Id = 12, Name = "Прочее" }
        );
    }
}