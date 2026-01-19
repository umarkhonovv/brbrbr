using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

internal class ClientRequestDraftCommentConfiguration : IEntityTypeConfiguration<ClientRequestDraftComment>
{
    public void Configure(EntityTypeBuilder<ClientRequestDraftComment> builder)
    {
        builder
            .HasOne(entity => entity.ClientRequestDraft)
            .WithMany(entity => entity.Comments)
            .HasForeignKey(entity => entity.ClientRequestDraftId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(entity =>entity.User)
            .WithMany(entity => entity.RequestDraftComments)
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
