using Darian.Service.Domain.Entities.Tools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Tools;

internal class ToolBrandConfiguration : IEntityTypeConfiguration<ToolBrand>
{
    public void Configure(EntityTypeBuilder<ToolBrand> builder)
    {
        builder
            .HasMany(entity => entity.Tools)
            .WithOne(entity => entity.Brand)
            .HasForeignKey(entity => entity.BrandId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}