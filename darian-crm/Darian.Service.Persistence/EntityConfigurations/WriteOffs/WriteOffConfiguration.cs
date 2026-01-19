using Darian.Service.Domain.Entities.Writeoffs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.WriteOffs;

public class WriteOffConfiguration : IEntityTypeConfiguration<WriteOff>
{
    public void Configure(EntityTypeBuilder<WriteOff> builder)
    {
        builder.HasKey(x => x.Id);

        //Add relationships
        builder.HasOne(w => w.Item)
            .WithMany(i => i.WriteOffs)
            .HasForeignKey(w => w.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // WriteOffReason
        builder.HasOne(w => w.WriteOffReason)
            .WithMany(r => r.WriteOffs)
            .HasForeignKey(w => w.WriteOffReasonId)
            .OnDelete(DeleteBehavior.SetNull);

        //Warehouse
        builder.HasOne(w => w.Warehouse)
            .WithMany(w => w.WriteOffs)
            .HasForeignKey(w => w.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        //BinLocation
        builder.HasOne(w => w.BinLocation)
            .WithMany(b => b.WriteOffs)
            .HasForeignKey(w => w.BinLocationId)
            .OnDelete(DeleteBehavior.Restrict);

        //BinLocationCell
        builder.HasOne(w => w.BinLocationCell)
            .WithMany(b => b.WriteOffs)
            .HasForeignKey(w => w.BinLocationCellId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //WriteOffStatus
        builder.HasOne(w => w.WriteOffStatus)
            .WithMany(s => s.WriteOffs)
            .HasForeignKey(w => w.WriteOffStatusId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //Worker
        
        builder.HasOne(w => w.Worker)
            .WithMany(w => w.WriteOffs)
            .HasForeignKey(w => w.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //Cleients
        
        builder.HasOne(w => w.Client)
            .WithMany(c => c.WriteOffs)
            .HasForeignKey(w => w.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}