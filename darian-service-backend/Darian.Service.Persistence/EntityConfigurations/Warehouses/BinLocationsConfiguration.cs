using Darian.Service.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Warehouses;

public class BinLocationsConfiguration : IEntityTypeConfiguration<BinLocation>
{
    public void Configure(EntityTypeBuilder<BinLocation> builder)
    {
        builder.HasKey(bl => bl.Id);

        builder.Property(bl => bl.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(bl => bl.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(bl => bl.Code)
            .IsUnique();

        builder.HasMany(bl => bl.Cells)
            .WithOne(c => c.BinLocation)
            .HasForeignKey(c => c.BinLocationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(bl => bl.Warehouse)
            .WithMany(w => w.BinLocations)
            .HasForeignKey(bl => bl.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(i => i.ItemWarehouses)
            .WithOne(iw => iw.BinLocation)
            .HasForeignKey(iw => iw.BinLocationId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // WriteOffs
        builder.HasMany(bl => bl.WriteOffs)
            .WithOne(w => w.BinLocation)
            .HasForeignKey(w => w.BinLocationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}