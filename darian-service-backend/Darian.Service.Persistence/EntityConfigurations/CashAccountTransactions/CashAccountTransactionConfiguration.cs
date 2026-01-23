using Darian.Service.Domain.Entities.CashAccountTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.CashAccountTransactions;

internal class CashAccountTransactionConfiguration : IEntityTypeConfiguration<CashAccountTransaction>
{
    public void Configure(EntityTypeBuilder<CashAccountTransaction> builder)
    {
        builder
            .HasOne(entity => entity.CashAccount)
            .WithOne(entity => entity.CashAccountTransaction)
            .HasForeignKey<CashAccountTransaction>(entity => entity.CashAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
