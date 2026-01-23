using Darian.Service.Domain.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Requests;

public class ClientRequestsConfiguration : IEntityTypeConfiguration<ClientRequest>
{
    public void Configure(EntityTypeBuilder<ClientRequest> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.HasOne(r => r.Client)
            .WithMany(c => c.Requests)
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.ServiceEntity)
            .WithMany(s => s.Requests)
            .HasForeignKey(r => r.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Worker)
            .WithMany(w => w.Requests)
            .HasForeignKey(r => r.WorkerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.RequestStatus)
            .WithMany(s => s.Requests)
            .HasForeignKey(r => r.RequestStatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.RequestType)
            .WithMany(s => s.Requests)
            .HasForeignKey(r => r.RequestTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Branch)
            .WithMany(s => s.Requests)
            .HasForeignKey(r => r.BranchId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(r => r.Assets)
            .WithOne(a => a.ClientRequest)
            .HasForeignKey(a => a.ClientRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cr => cr.Item)
            .WithMany(i => i.ClientRequests)
            .HasForeignKey(cr => cr.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(w => w.Usages)
            .WithOne(u => u.ClientRequest)
            .HasForeignKey(u => u.ClientRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.InventoryTransfers)
            .WithOne(it => it.ClientRequest)
            .HasForeignKey(it => it.ClientRequestId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}