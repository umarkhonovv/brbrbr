using Darian.Service.Domain.Entities.Tools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Tools;

internal class ToolAssetConfiguration : IEntityTypeConfiguration<ToolAsset>
{
    public void Configure(EntityTypeBuilder<ToolAsset> builder)
    {
        builder
            .HasOne(entity => entity.Tool)
            .WithMany(entity => entity.Assets)
            .HasForeignKey(entity => entity.ToolId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}