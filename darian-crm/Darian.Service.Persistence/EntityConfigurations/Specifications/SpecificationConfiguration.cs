using Darian.Service.Domain.Entities.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Specifications;

public class SpecificationConfiguration : IEntityTypeConfiguration<Specification>
{
    public void Configure(EntityTypeBuilder<Specification> builder)
    {
        builder.HasKey(entity => entity.Id);

        builder
            .HasOne(entity => entity.Item)
            .WithMany()
            .HasForeignKey(entity => entity.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(s => s.Assets)
            .WithOne(asset => asset.Specification)
            .HasForeignKey(x => x.SpecificationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}