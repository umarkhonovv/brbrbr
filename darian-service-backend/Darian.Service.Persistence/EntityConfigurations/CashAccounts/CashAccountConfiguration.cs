using Darian.Service.Domain.Entities.CashAccounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.CashAccounts;

public class CashAccountConfiguration : IEntityTypeConfiguration<CashAccount>
{
    public void Configure(EntityTypeBuilder<CashAccount> builder)
    {
        builder
            .HasMany(entity => entity.Users)
            .WithOne(entity => entity.CashAccount)
            .HasForeignKey(entity => entity.CashAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(entity => entity.Workers)
            .WithOne(entity => entity.CashAccount)
            .HasForeignKey(entity => entity.CashAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}