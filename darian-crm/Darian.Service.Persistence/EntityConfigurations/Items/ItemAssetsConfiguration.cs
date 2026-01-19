using Darian.Service.Domain.Entities.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class ItemAssetsConfiguration : IEntityTypeConfiguration<ItemAsset>
{
    public void Configure(EntityTypeBuilder<ItemAsset> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Item)
            .WithMany(x => x.Assets)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}