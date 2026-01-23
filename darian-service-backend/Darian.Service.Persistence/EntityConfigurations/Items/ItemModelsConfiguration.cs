using Darian.Service.Domain.Entities.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class ItemModelsConfiguration : IEntityTypeConfiguration<ItemModel>
{
    public void Configure(EntityTypeBuilder<ItemModel> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(x => x.Items)
            .WithOne(x => x.ItemModel)
            .HasForeignKey(x => x.ItemModelId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasOne(x => x.Brand)
            .WithMany(x => x.ItemModels)
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.SetNull);

    }
}