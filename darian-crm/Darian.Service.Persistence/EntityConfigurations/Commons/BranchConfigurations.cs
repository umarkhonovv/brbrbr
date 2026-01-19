using Darian.Service.Domain.Entities.Commons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Commons;

public class BranchConfigurations: IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasKey(x => x.Id);

        
        builder.HasOne(b => b.Region)
            .WithMany(r => r.Branches)
            .HasForeignKey(b => b.RegionId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Configure the one-to-many relationship with Warehouses
        
        builder.HasMany(b => b.Warehouses)
            .WithOne(w => w.Branch)
            .HasForeignKey(w => w.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}