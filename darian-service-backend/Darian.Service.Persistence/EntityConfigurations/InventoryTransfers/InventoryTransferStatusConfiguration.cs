using Darian.Service.Domain.Entities.InventoryTransfers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.InventoryTransfers;

public class InventoryTransferStatusConfiguration : IEntityTypeConfiguration<InventoryTransferStatus>
{
    public void Configure(EntityTypeBuilder<InventoryTransferStatus> builder)
    {
        builder.HasKey(x => x.Id);

        //Autoincrement Id
        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd()
            .IsRequired();


        builder.HasMany(x => x.InventoryTransfers)
            .WithOne(x => x.Status)
            .HasForeignKey(x => x.StatusId)
            .OnDelete(DeleteBehavior.SetNull);

        //Seed Data: Requested, Approved, Rejected

        builder.HasData(
            new InventoryTransferStatus
            {
                Id = 1,
                Name = "Requested",
                NameUz = "So'rov yuborildi",
                NameRu = "Запрошено"
            },
            new InventoryTransferStatus
            {
                Id = 2,
                Name = "Approved", NameUz = "Tasdiqlandi", NameRu = "Одобрено"
            },
            new InventoryTransferStatus
            {
                Id = 3,
                Name = "Rejected", NameUz = "Rad etildi", NameRu = "Отклонено"
            },
            new InventoryTransferStatus
            {
                Id = 4,
                Name = "Pending",
                NameUz = "Kutilmoqda",
                NameRu = "В ожидании"
            }
            
            //Finished status
            , new InventoryTransferStatus
            {
                Id = 5,
                Name = "Finished",
                NameUz = "Tugallandi",
                NameRu = "Завершено"
            }
            
        );
    }
}