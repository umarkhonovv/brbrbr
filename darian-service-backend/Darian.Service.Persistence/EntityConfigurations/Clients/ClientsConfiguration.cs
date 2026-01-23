using Darian.Service.Domain.Entities.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Clients;

public class ClientsConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.HasKey(x => x.Id);

        // Card code should be unique and AutoIncrement like C-0001, C-0002, etc.

        //Auto inferment for Id
        
        builder.Property(c => c.Id).ValueGeneratedOnAdd();
        
        builder.HasIndex(c => c.CardCode).IsUnique();
        builder.HasIndex(c => c.PhoneNumber).IsUnique();

        builder.HasOne(c => c.Group)
            .WithMany(g => g.Clients)
            .HasForeignKey(c => c.GroupId)
            .OnDelete(DeleteBehavior.Restrict);


        //Regions 
        builder.HasOne(c => c.Region)
            .WithMany(r => r.Clients)
            .HasForeignKey(c => c.RegionId)
            .OnDelete(DeleteBehavior.Restrict);

        //Districts
        builder.HasOne(c => c.District)
            .WithMany(d => d.Clients)
            .HasForeignKey(c => c.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        //Villages
        builder.HasOne(c => c.Village)
            .WithMany(v => v.Clients)
            .HasForeignKey(c => c.VillageId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //WriteOffs
        
        builder.HasMany(c => c.WriteOffs)
            .WithOne(w => w.Client)
            .HasForeignKey(w => w.ClientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}