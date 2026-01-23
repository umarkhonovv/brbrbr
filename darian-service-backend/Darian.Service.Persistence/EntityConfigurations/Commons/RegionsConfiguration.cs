using Darian.Service.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Commons;

public class RegionsConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("regions");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasColumnName("id");

        builder.Property(r => r.SoatoId).HasColumnName("soato_id");
        builder.Property(r => r.NameUz).HasColumnName("name_uz").HasMaxLength(60);
        builder.Property(r => r.NameOz).HasColumnName("name_oz").HasMaxLength(60);
        builder.Property(r => r.NameRu).HasColumnName("name_ru").HasMaxLength(60);
        builder.Property(r => r.RegionCarNumber).HasColumnName("car_region_number").HasMaxLength(2);


        builder.HasMany(r => r.Branches)
            .WithOne(b => b.Region)
            .HasForeignKey(b => b.RegionId);
    }
}