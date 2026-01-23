using Darian.Service.Domain.Entities.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Tasks;

internal class TaskEntityConfiguration : IEntityTypeConfiguration<TaskEntity>
{
    public void Configure(EntityTypeBuilder<TaskEntity> builder)
    {
        builder
            .HasOne(entity => entity.AssignedTo)
            .WithMany(entity => entity.Tasks)
            .HasForeignKey(entity => entity.AssignedToId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.Request)
            .WithMany(entity => entity.Tasks)
            .HasForeignKey(entity => entity.RequestId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder
            .HasOne(entity => entity.RequestDraft)
            .WithMany(entity => entity.Tasks)
            .HasForeignKey(entity => entity.RequestDraftId)
            .OnDelete(DeleteBehavior.ClientSetNull);

    }
}
