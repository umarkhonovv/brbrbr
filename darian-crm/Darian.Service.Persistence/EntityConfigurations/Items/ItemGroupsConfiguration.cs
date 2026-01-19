using Darian.Service.Domain.Entities.Items;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Darian.Service.Persistence.EntityConfigurations.Items;

public class ItemGroupsConfiguration : IEntityTypeConfiguration<ItemGroup>
{
    public void Configure(EntityTypeBuilder<ItemGroup> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(x => x.Items)
            .WithOne(x => x.Group)
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);


        //Add data AIR CONDITIONER, DISHWASHER, FAN, FREEZER, GAS HOBS, GAS STOVE, HOOD, MEAT GRINDER, MICROWAVE, OIL HEATER, OWEN, REFRIGERATOR, STEAM IRON, TV, VACUUM CLEANER, WASHING MACHINE, WATER DISPENSER, BLENDER, CHOPPER, GRILL, HAIR DRYER, KETTLE, MIXER, RICE COOKER, STYLER, DRYER
        //Note: Translate in russian language

        builder.HasData(
            new ItemGroup { Id = 1, Name = "Кондиционер" },
            new ItemGroup { Id = 2, Name = "Посудомоечная машина" },
            new ItemGroup { Id = 3, Name = "Вентилятор" },
            new ItemGroup { Id = 4, Name = "Морозильник" },
            new ItemGroup { Id = 5, Name = "Газовая варочная панель" },
            new ItemGroup { Id = 6, Name = "Газовая плита" },
            new ItemGroup { Id = 7, Name = "Вытяжка" },
            new ItemGroup { Id = 8, Name = "Мясорубка" },
            new ItemGroup { Id = 9, Name = "Микроволновая печь" },
            new ItemGroup { Id = 10, Name = "Масляный обогреватель" },
            new ItemGroup { Id = 11, Name = "Духовка" },
            new ItemGroup { Id = 12, Name = "Холодильник" },
            new ItemGroup { Id = 13, Name = "Паровой утюг" },
            new ItemGroup { Id = 14, Name = "Телевизор" },
            new ItemGroup { Id = 15, Name = "Пылесос" },
            new ItemGroup { Id = 16, Name = "Стиральная машина" },
            new ItemGroup { Id = 17, Name = "Кулер для воды" },
            new ItemGroup { Id = 18, Name = "Блендер" },
            new ItemGroup { Id = 19, Name = "Измельчитель" },
            new ItemGroup { Id = 20, Name = "Гриль" },
            new ItemGroup { Id = 21, Name = "Фен" },
            new ItemGroup { Id = 22, Name = "Чайник" },
            new ItemGroup { Id = 23, Name = "Миксер" },
            new ItemGroup { Id = 24, Name = "Рисоварка" },
            new ItemGroup { Id = 25, Name = "Стилер" },
            new ItemGroup { Id = 26, Name = "Сушилка" });
    }
}