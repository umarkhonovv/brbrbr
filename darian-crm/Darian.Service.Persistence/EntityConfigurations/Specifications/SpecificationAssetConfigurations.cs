using Darian.Service.Domain.Entities.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Specifications;

public class SpecificationAssetConfigurations : IEntityTypeConfiguration<SpecificationAsset>
{
    public void Configure(EntityTypeBuilder<SpecificationAsset> builder)
    {
        builder.HasKey(sa => sa.Id);

        builder.Property(sa => sa.Id)
            .ValueGeneratedOnAdd();

        builder.HasOne(sa => sa.Specification)
            .WithMany(s => s.Assets)
            .HasForeignKey(sa => sa.SpecificationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}