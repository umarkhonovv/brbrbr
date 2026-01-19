using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

internal class ClientRequestCommentConfiguration : IEntityTypeConfiguration<ClientRequestComment>
{
    public void Configure(EntityTypeBuilder<ClientRequestComment> builder)
    {
        builder
            .HasOne(entity => entity.ClientRequest)
            .WithMany(entity => entity.Comments)
            .HasForeignKey(entity => entity.ClientRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(entity => entity.User)
            .WithMany(entity => entity.RequestComments)
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
