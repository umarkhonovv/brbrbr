using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

public class RequestAssetKeysConfiguration : IEntityTypeConfiguration<RequestAssetKeys>
{
    public void Configure(EntityTypeBuilder<RequestAssetKeys> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(a => a.ClientRequest)
            .WithMany(r => r.Assets)
            .HasForeignKey(a => a.ClientRequestId);
    }
}