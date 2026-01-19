using Darian.Service.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Commons;

public class QuarterConfigurations : IEntityTypeConfiguration<Quarter>
{
    public void Configure(EntityTypeBuilder<Quarter> builder)
    {
        builder.ToTable("quarters");

        builder.HasKey(q => q.Id);
        builder.Property(q => q.Id).HasColumnName("id");

        builder.Property(q => q.DistrictId).HasColumnName("district_id").IsRequired();
        builder.Property(q => q.Name).HasColumnName("name").HasMaxLength(255);

        builder.HasOne(q => q.District)
            .WithMany(d => d.Quarters)
            .HasForeignKey(q => q.DistrictId)
            .HasConstraintName("FK_quarters_districts_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}