using Darian.Service.Domain.Entities.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.PurchaseDocuments;

public class PurchaseDocumentsConfiguration : IEntityTypeConfiguration<PurchaseDocument>
{
    public void Configure(EntityTypeBuilder<PurchaseDocument> builder)
    {
        builder.HasKey(x => x.Id);
        
        // Relationships
        builder.HasOne(p => p.Supplier)
            .WithMany(s => s.PurchaseDocuments)
            .HasForeignKey(p => p.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}