using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Cars;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Persistence.EntityConfigurations.Cars
{
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(c => c.Number)
                .IsUnique();

            builder.Property(c => c.Model)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Number)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(c => c.Region)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Attorney)
                .IsRequired();

            builder.Property(c => c.OdometerCurrent)
                .IsRequired();

            builder.HasMany(c => c.Expenses)
                .WithOne(e => e.Car)
                .HasForeignKey(e => e.CarId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
