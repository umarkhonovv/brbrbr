using Darian.Service.Domain.Entities.InventoryTransfers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.InventoryTransfers;

public class InventoryTransferConfiguration : IEntityTypeConfiguration<InventoryTransfer>
{
    public void Configure(EntityTypeBuilder<InventoryTransfer> builder)
    {
        builder
            .HasOne(entity => entity.Status)
            .WithMany()
            .HasForeignKey(entity => entity.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.FromWarehouse)
            .WithMany()
            .HasForeignKey(entity => entity.FromWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.ToWarehouse)
            .WithMany()
            .HasForeignKey(entity => entity.ToWarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.FromBinLocation)
            .WithMany()
            .HasForeignKey(entity => entity.FromBinLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.ToBinLocation)
            .WithMany()
            .HasForeignKey(entity => entity.ToBinLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.FromBinLocationCell)
            .WithMany()
            .HasForeignKey(entity => entity.FromBinLocationCellId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.ToBinLocationCell)
            .WithMany()
            .HasForeignKey(entity => entity.ToBinLocationCellId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Status)
            .WithMany(x => x.InventoryTransfers)
            .HasForeignKey(x => x.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Worker)
            .WithMany(x => x.InventoryTransfers)
            .HasForeignKey(x => x.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Assets)
            .WithOne(x => x.InventoryTransfer)
            .HasForeignKey(x => x.InventoryTransferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.Warranty)
            .HasMaxLength(200);

    }
}