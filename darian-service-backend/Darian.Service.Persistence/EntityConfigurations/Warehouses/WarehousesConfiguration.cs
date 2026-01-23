using Darian.Service.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Warehouses;

public class WarehousesConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(100);

        
        builder.Property(w => w.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(w => w.Code)
            .IsUnique();
        
        builder.HasMany(w => w.BinLocations)
            .WithOne(bl => bl.Warehouse)
            .HasForeignKey(bl => bl.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(i => i.ItemWarehouses)
            .WithOne(iw => iw.Warehouse)
            .HasForeignKey(iw => iw.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Writeoff
        
        builder.HasMany(w => w.WriteOffs)
            .WithOne(w => w.Warehouse)
            .HasForeignKey(w => w.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(entity => entity.Branch)
            .WithMany(entity => entity.Warehouses)
            .HasForeignKey(entity => entity.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(w => w.UsageItems)
            .WithOne(ui => ui.Warehouse)
            .HasForeignKey(ui => ui.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}