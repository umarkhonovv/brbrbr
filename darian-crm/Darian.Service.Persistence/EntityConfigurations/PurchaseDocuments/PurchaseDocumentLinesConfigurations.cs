using Darian.Service.Domain.Entities.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.PurchaseDocuments;

public class PurchaseDocumentLinesConfigurations : IEntityTypeConfiguration<PurchaseDocumentLine>
{
    public void Configure(EntityTypeBuilder<PurchaseDocumentLine> builder)
    {
        builder.HasKey(x => x.Id);

        // Relationships
        builder.HasOne(p => p.PurchaseDocument)
            .WithMany(p => p.DocumentLines)
            .HasForeignKey(p => p.PurchaseDocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Item)
            .WithMany(i => i.PurchaseDocumentLines)
            .HasForeignKey(p => p.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Warehouse)
            .WithMany(w => w.PurchaseDocumentLines)
            .HasForeignKey(p => p.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.BinLocation)
            .WithMany(b => b.PurchaseDocumentLines)
            .HasForeignKey(p => p.BinLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.BinLocationCell)
            .WithMany(b => b.PurchaseDocumentLines)
            .HasForeignKey(p => p.BinLocationCellId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}