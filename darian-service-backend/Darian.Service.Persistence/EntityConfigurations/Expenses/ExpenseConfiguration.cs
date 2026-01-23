using Darian.Service.Domain.Entities.Expenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Persistence.EntityConfigurations.Expenses
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(e => e.Odometer)
                .IsRequired();

            builder.Property(e => e.PartsMileage)
                .IsRequired();

            builder.Property(e => e.Comment)
                .HasMaxLength(1000) 
                .IsRequired(false); 


            builder.HasOne(e => e.Car)
                .WithMany(c => c.Expenses)
                .HasForeignKey(e => e.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Assets)
                .WithOne(a => a.Expense)
                .HasForeignKey(a => a.ExpenseId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
