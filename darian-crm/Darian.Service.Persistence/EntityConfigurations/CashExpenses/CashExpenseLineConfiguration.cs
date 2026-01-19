using Darian.Service.Domain.Entities.CashExpenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.CashExpenses;

internal class CashExpenseLineConfiguration : IEntityTypeConfiguration<CashExpenseLine>
{
    public void Configure(EntityTypeBuilder<CashExpenseLine> builder)
    {
        builder
            .HasOne(entity => entity.User)
            .WithMany(entity => entity.CashExpenseLines)
            .HasForeignKey(entity => entity.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.Worker)
            .WithMany(entity => entity.CashExpenseLines)
            .HasForeignKey(entity => entity.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.Request)
            .WithOne(entity => entity.CashExpenseLine)
            .HasForeignKey<CashExpenseLine>(entity => entity.RequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(entity => entity.CreateByUser)
            .WithMany()
            .HasForeignKey(entity => entity.CreateByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}