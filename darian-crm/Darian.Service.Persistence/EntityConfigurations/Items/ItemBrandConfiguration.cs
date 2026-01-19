using Darian.Service.Domain.Entities.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class ItemBrandConfiguration : IEntityTypeConfiguration<ItemBrand>
{
    public void Configure(EntityTypeBuilder<ItemBrand> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(x => x.Items)
            .WithOne(x => x.Brand)
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);
        
        //ItemModels
        builder.HasMany(x => x.ItemModels)
            .WithOne(x => x.Brand)
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(
            new ItemBrand { Id = 1, Name = "IMMER" },
            new ItemBrand { Id = 2, Name = "ZIFFLER" },
            new ItemBrand { Id = 3, Name = "RULLS" },
            new ItemBrand { Id = 4, Name = "GREE" },
            new ItemBrand { Id = 5, Name = "SKYWORTH" },
            new ItemBrand { Id = 6, Name = "UGUR" },
            new ItemBrand { Id = 7, Name = "HISENSE" },
            new ItemBrand { Id = 8, Name = "MOONX" }
        );
    }
}