using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Usages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class ItemsConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.ItemType)
            .IsRequired();
        
        builder.Property(x => x.MinQuantity)
            .HasDefaultValue(1);

        builder.HasOne(x => x.Brand)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Assets)
            .WithOne(x => x.Item)
            .HasForeignKey(x => x.ItemId)
            .OnDelete(DeleteBehavior.Cascade);


        builder.HasOne(x => x.Group)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(i => i.ItemWarehouses)
            .WithOne(iw => iw.Item)
            .HasForeignKey(iw => iw.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        //Writeoff

        builder.HasMany(i => i.WriteOffs)
            .WithOne(w => w.Item)
            .HasForeignKey(w => w.ItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unit of Measure
        builder.HasOne(i => i.UnitOfMeasure)
            .WithMany(u => u.Items)
            .HasForeignKey(i => i.UnitOfMeasureId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(i => i.UsageItems)
            .WithOne(ui => ui.Item)
            .HasForeignKey(ui => ui.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // Item Model
        builder.HasOne(i => i.ItemModel)
            .WithMany(im => im.Items)
            .HasForeignKey(i => i.ItemModelId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasMany(i => i.ClientRequests)
            .WithOne(cr => cr.Item)
            .HasForeignKey(cr => cr.ItemId);
    }
}