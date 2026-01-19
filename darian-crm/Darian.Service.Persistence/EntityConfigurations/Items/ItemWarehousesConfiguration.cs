using Darian.Service.Domain.Entities.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class ItemWarehousesConfiguration : IEntityTypeConfiguration<ItemWarehouse>
{
    public void Configure(EntityTypeBuilder<ItemWarehouse> builder)
    {
        // Composite primary key
        builder.HasKey(iw => iw.Id);

        builder.HasIndex(iw => new { iw.ItemId, iw.WarehouseId })
            .IsUnique();

        // Configure relationships (WITH navigation props)
        builder.HasOne(iw => iw.Item)
            .WithMany(i => i.ItemWarehouses)
            .HasForeignKey(iw => iw.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(iw => iw.Warehouse)
            .WithMany(w => w.ItemWarehouses)
            .HasForeignKey(iw => iw.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(iw => iw.BinLocation)
            .WithMany(w => w.ItemWarehouses)
            .HasForeignKey(iw => iw.BinLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(iw => iw.BinLocationCell)
            .WithMany(w => w.ItemWarehouses)
            .HasForeignKey(iw => iw.BinLocationCellId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(x => x.Assets)
            .WithOne(x => x.ItemWarehouse)
            .HasForeignKey(x => x.ItemWarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}