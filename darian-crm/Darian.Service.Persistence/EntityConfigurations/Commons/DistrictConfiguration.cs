using Darian.Service.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Commons;

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.ToTable("districts");

        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id");

        builder.Property(d => d.RegionId).HasColumnName("region_id").IsRequired();
        builder.Property(d => d.SoatoId).HasColumnName("soato_id");
        builder.Property(d => d.NameUz).HasColumnName("name_uz").HasMaxLength(100);
        builder.Property(d => d.NameOz).HasColumnName("name_oz").HasMaxLength(100);
        builder.Property(d => d.NameRu).HasColumnName("name_ru").HasMaxLength(100);

        builder.HasOne(d => d.Region)
            .WithMany(r => r.Districts)
            .HasForeignKey(d => d.RegionId)
            .HasConstraintName("FK_districts_regions_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}