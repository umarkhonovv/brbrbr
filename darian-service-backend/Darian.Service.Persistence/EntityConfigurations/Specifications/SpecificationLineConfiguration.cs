using Darian.Service.Domain.Entities.Specifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Specifications;

public class SpecificationLineConfiguration : IEntityTypeConfiguration<SpecificationLine>
{
    public void Configure(EntityTypeBuilder<SpecificationLine> builder)
    {
        builder.HasKey(entity => entity.Id);

        builder
            .HasOne(entity => entity.Item)
            .WithMany()
            .HasForeignKey(entity => entity.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.Specification)
            .WithMany(entity => entity.Lines)
            .HasForeignKey(entity => entity.SpecificationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}