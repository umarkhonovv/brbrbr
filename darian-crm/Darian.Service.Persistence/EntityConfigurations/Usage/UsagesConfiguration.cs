using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Usage;

public class UsagesConfiguration : IEntityTypeConfiguration<Domain.Entities.Usages.Usage>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Usages.Usage> builder)
    {
        builder.HasKey(u => u.Id);

        builder.HasMany(u => u.UsageItems)
            .WithOne(ui => ui.Usage)
            .HasForeignKey(ui => ui.UsageId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(u => u.ClientRequest)
            .WithMany(cr => cr.Usages)
            .HasForeignKey(u => u.ClientRequestId)
            .OnDelete(DeleteBehavior.Cascade);

    }
    
}