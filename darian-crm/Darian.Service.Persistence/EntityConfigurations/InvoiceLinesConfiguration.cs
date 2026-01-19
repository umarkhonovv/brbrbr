using Darian.Service.Domain.Entities.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations;

public class InvoiceLinesConfiguration : IEntityTypeConfiguration<InvoiceLines>
{
    public void Configure(EntityTypeBuilder<InvoiceLines> builder)
    {
        builder.HasKey(l => l.Id);

        builder
            .HasOne(l => l.Item)
            .WithMany(s => s.InvoiceLines)
            .HasForeignKey(l => l.ItemId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent delete if in use
        
    }
}