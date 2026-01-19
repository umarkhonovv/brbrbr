using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

internal class ClientRequestDraftConfiguration : IEntityTypeConfiguration<ClientRequestDraft>
{
    public void Configure(EntityTypeBuilder<ClientRequestDraft> builder)
    {
        builder
            .HasOne(entity => entity.Client)
            .WithMany(entity => entity.ClientRequestDrafts)
            .HasForeignKey(entity => entity.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.ItemGroup)
            .WithMany()
            .HasForeignKey(entity => entity.ItemGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.ItemBrand)
            .WithMany()
            .HasForeignKey(entity => entity.ItemBrandId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
