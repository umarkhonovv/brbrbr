using Darian.Service.Domain.Entities.Installments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Installments;

internal class InstallmentAssetConfiguration : IEntityTypeConfiguration<InstallmentAsset>
{
    public void Configure(EntityTypeBuilder<InstallmentAsset> builder)
    {
        builder
            .HasOne(entity => entity.Installment)
            .WithMany(entity => entity.Assets)
            .HasForeignKey(entity  => entity.InstallmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
