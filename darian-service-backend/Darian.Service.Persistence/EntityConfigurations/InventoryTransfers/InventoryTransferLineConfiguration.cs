using Darian.Service.Domain.Entities.InventoryTransfers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.InventoryTransfers;

public class InventoryTransferLineConfiguration : IEntityTypeConfiguration<InventoryTransferLine>
{
    public void Configure(EntityTypeBuilder<InventoryTransferLine> builder)
    {
        builder
            .HasOne(entity => entity.InventoryTransfer)
            .WithMany(entity => entity.Lines)
            .HasForeignKey(entity => entity.InventoryTransferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.Item)
            .WithMany()
            .HasForeignKey(entity => entity.ItemId)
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
    }
}