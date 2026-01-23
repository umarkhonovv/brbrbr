using Darian.Service.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Commons;

public class VillageConfigurations : IEntityTypeConfiguration<Village>
{
    public void Configure(EntityTypeBuilder<Village> builder)
    {
        builder.ToTable("villages");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasColumnName("id");

        builder.Property(v => v.SoatoId).HasColumnName("soato_id");
        builder.Property(v => v.DistrictId).HasColumnName("district_id").IsRequired();
        builder.Property(v => v.NameUz).HasColumnName("name_uz").HasMaxLength(100);
        builder.Property(v => v.NameOz).HasColumnName("name_oz").HasMaxLength(100);
        builder.Property(v => v.NameRu).HasColumnName("name_ru").HasMaxLength(100);

        builder.HasOne(v => v.District)
            .WithMany(d => d.Villages)
            .HasForeignKey(v => v.DistrictId)
            .HasConstraintName("FK_villages_districts_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}