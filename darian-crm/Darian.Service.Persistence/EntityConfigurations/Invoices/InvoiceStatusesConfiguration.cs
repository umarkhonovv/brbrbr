using Darian.Service.Domain.Entities.Invoices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Invoices;

internal class InvoiceStatusesConfiguration : IEntityTypeConfiguration<InvoiceStatus>
{
    public void Configure(EntityTypeBuilder<InvoiceStatus> builder)
    {
        builder
            .HasMany(entity => entity.Invoices)
            .WithOne(entity => entity.InvoiceStatus)
            .HasForeignKey(entity => entity.InvoiceStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasData([
                new () { Id = 1, Name = "Новый", },
                new () { Id = 2, Name = "Отгружен" },
                ]);
    }
}