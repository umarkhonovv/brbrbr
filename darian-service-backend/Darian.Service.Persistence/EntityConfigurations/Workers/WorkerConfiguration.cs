using Darian.Service.Domain.Entities.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Workers;

public class WorkerConfiguration: IEntityTypeConfiguration<Worker>
{
    public void Configure(EntityTypeBuilder<Worker> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.HasIndex(c => c.Code).IsUnique();

 
        builder.HasOne(w => w.Group)
            .WithMany(g => g.Workers)
            .HasForeignKey(w => w.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(w => w.Branch)
            .WithMany(b => b.Workers)
            .HasForeignKey(w => w.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //WriteOffs
        builder.HasMany(w => w.WriteOffs)
            .WithOne(w => w.Worker)
            .HasForeignKey(w => w.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);
     
        
        builder
            .HasOne(worker => worker.User)
            .WithOne(user => user.Worker)
            .HasForeignKey<Worker>(worker => worker.UserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(x => x.InventoryTransfers)
            .WithOne(x => x.Worker)
            .HasForeignKey(x => x.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Cars)
            .WithOne(w => w.Worker)
            .HasForeignKey(w => w.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}