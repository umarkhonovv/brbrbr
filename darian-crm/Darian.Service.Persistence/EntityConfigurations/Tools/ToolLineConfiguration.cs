using Darian.Service.Domain.Entities.Tools;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Tools;

internal class ToolLineConfiguration : IEntityTypeConfiguration<ToolLine>
{
    public void Configure(EntityTypeBuilder<ToolLine> builder)
    {
        builder
            .HasOne(entity => entity.Tool)
            .WithMany(entity => entity.Lines)
            .HasForeignKey(entity => entity.ToolId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.Worker)
            .WithMany()
            .HasForeignKey(entity => entity.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}