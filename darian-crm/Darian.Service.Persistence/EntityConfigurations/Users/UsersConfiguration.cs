using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Workers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Users;

public class UsersConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder
            .HasIndex(u => u.UserName)
            .IsUnique();

        /*builder.HasData(new User
        {
            FirstName = "Admin",
            LastName = "User",
            UserName = "admin",
            Password = "admin",
            StatusId = 1,
            RoleId = 1
        });*/

        builder.HasOne(u => u.Branch)
            .WithMany(b => b.Users)
            .HasForeignKey(u => u.BranchId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(u => u.Status)
            .WithMany(s => s.Users)
            .HasForeignKey(u => u.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.CreatedBy)
            .WithMany()
            .HasForeignKey(entity => entity.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.ModifiedBy)
            .WithMany()
            .HasForeignKey(entity => entity.ModifiedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.CanceledBy)
            .WithMany()
            .HasForeignKey(entity => entity.CanceledById)
            .OnDelete(DeleteBehavior.Restrict);

        //One-to-one relation with Worker

        builder
            .HasOne(user => user.Worker)
            .WithOne(worker => worker.User)
            .HasForeignKey<Worker>(worker => worker.UserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}