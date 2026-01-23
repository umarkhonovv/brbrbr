using Darian.Service.Domain.Entities.Suppliers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Suppliers;

public class SuppliersConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.HasMany(s => s.PurchaseDocuments)
            .WithOne(pd => pd.Supplier)
            .HasForeignKey(pd => pd.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //Add seed 
        
        builder.HasData(
            new Supplier { Id = 1, Name = "Supplier A" },
            new Supplier { Id = 2, Name = "Supplier B" },
            new Supplier { Id = 3, Name = "Supplier C" }
        );
    }
}