using Darian.Service.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Warehouses;

public class BinLocationCellsConfiguration : IEntityTypeConfiguration<BinLocationCell>
{
    public void Configure(EntityTypeBuilder<BinLocationCell> builder)
    {
        builder.HasKey(blc => blc.Id);

        builder.Property(blc => blc.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(blc => blc.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(blc => blc.Code)
            .IsUnique();

        builder.HasOne(blc => blc.BinLocation)
            .WithMany(bl => bl.Cells)
            .HasForeignKey(blc => blc.BinLocationId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(i => i.ItemWarehouses)
            .WithOne(iw => iw.BinLocationCell)
            .HasForeignKey(iw => iw.BinLocationCellId)
            .OnDelete(DeleteBehavior.Restrict); 
        
        // WriteOffs
        builder.HasMany(blc => blc.WriteOffs)
            .WithOne(w => w.BinLocationCell)
            .HasForeignKey(w => w.BinLocationCellId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}