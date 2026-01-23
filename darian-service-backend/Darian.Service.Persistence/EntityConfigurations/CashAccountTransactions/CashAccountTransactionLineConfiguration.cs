using Darian.Service.Domain.Entities.CashAccountTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.CashAccountTransactions;

internal class CashAccountTransactionLineConfiguration : IEntityTypeConfiguration<CashAccountTransactionLine>
{
    public void Configure(EntityTypeBuilder<CashAccountTransactionLine> builder)
    {
        builder
            .HasOne(entity => entity.CashAccountTransaction)
            .WithMany(entity => entity.Lines)
            .HasForeignKey(entity => entity.CashAccountTransactionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.CreatedBy)
            .WithMany()
            .HasForeignKey(entity => entity.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.User)
            .WithMany()
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
