using Darian.Service.Domain.Entities.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class ItemWarehouseAssetsConfigurations : IEntityTypeConfiguration<ItemWarehouseAsset>
{
    public void Configure(EntityTypeBuilder<ItemWarehouseAsset> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.ItemWarehouse)
            .WithMany(x => x.Assets)
            .HasForeignKey(x => x.ItemWarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}