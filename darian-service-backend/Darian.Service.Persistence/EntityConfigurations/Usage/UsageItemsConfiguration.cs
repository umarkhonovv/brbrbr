using Darian.Service.Domain.Entities.Usages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Usage;

public class UsageItemsConfiguration : IEntityTypeConfiguration<UsageItem>
{
    public void Configure(EntityTypeBuilder<UsageItem> builder)
    {
        builder.HasKey(ui => ui.Id);

        builder.HasOne(ui => ui.Usage)
            .WithMany(u => u.UsageItems)
            .HasForeignKey(ui => ui.UsageId);

        builder.HasOne(ui => ui.Item)
            .WithMany(i => i.UsageItems) // 👈 must point to correct navigation
            .HasForeignKey(ui => ui.ItemId);

        // Warehouse ↔ UsageItem
        builder.HasOne(ui => ui.Warehouse)
            .WithMany(w => w.UsageItems)
            .HasForeignKey(ui => ui.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}