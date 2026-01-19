using Darian.Service.Domain.Entities.CashExpenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.CashExpenses;

internal class CashExpenseConfiguration : IEntityTypeConfiguration<CashExpense>
{
    public void Configure(EntityTypeBuilder<CashExpense> builder)
    {
        builder
            .HasOne(entity => entity.CashAccount)
            .WithOne(entity => entity.CashExpense)
            .HasForeignKey<CashExpense>(entity => entity.CashAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(entity => entity.Lines)
            .WithOne(entity => entity.CashExpense)
            .HasForeignKey(entity => entity.CashExpenseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}