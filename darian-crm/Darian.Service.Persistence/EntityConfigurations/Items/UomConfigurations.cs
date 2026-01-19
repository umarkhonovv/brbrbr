using Darian.Service.Domain.Entities.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class UomConfigurations : IEntityTypeConfiguration<UnitOfMeasure>
{
    public void Configure(EntityTypeBuilder<UnitOfMeasure> builder)
    {
        builder.Property(x => x.Id)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(x => x.Items)
            .WithOne(x => x.UnitOfMeasure)
            .HasForeignKey(x => x.UnitOfMeasureId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}