using ClosedXML.Excel;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Enums;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using DocumentFormat.OpenXml.Office2019.Drawing.Ink;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.Items.Services;

public class ItemsService(
    ApplicationDbContext dbContext,
    IEntityRepositoryBase<Item, ApplicationDbContext> repository,
    IItemBrandsService itemBrandsService) : IItemsService
{
    private int _currentCodeNumber;


    public IQueryable<Item> Get(Expression<Func<Item, bool>>? predicate = null)
    {
        var query = dbContext.Items
            .Include(x => x.Assets)
            .Include(x => x.Brand)
            .Include(x => x.Group)
            .Where(predicate ?? (r => true));

        return query;
    }

    public async Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Items.Include(x => x.Assets)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Item?> CreateAsync(Item item, CancellationToken cancellationToken = default)
    {
        return await repository.CreateAsync(item, cancellationToken: cancellationToken);
    }

    public async Task<bool> CreateRangeAsync(IEnumerable<Item> items, CancellationToken cancellationToken = default)
    {
        return await repository.CreateRangeAsync(items, cancellationToken: cancellationToken);
    }

    public async Task<Item?> UpdateAsync(Item item, CancellationToken cancellationToken = default)
    {
        return await repository.UpdateAsync(item, cancellationToken: cancellationToken);
    }

    public async Task<Item?> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<bool> ImportItemsFromExcelAsync(IFormFile? excelFile, CancellationToken cancellationToken = default)
    {
        if (excelFile is not { Length: > 0 })
            return false;

        await using var stream = excelFile.OpenReadStream();
        var workbook = new XLWorkbook(stream);

        if (workbook.Worksheets.Count == 0)
            throw new Exception("No worksheets found in the Excel file.");

        var itemBrands = await itemBrandsService.GetBrands().ToListAsync(cancellationToken: cancellationToken);

        //I stored ItemGroups in Russian @but I received the Excel file in English, so I need to translate it. Create @dictionary in @English key and Value in group id in russian.
        // English values are: AIR CONDITIONER, DISHWASHER, FAN, FREEZER, GAS HOBS, GAS STOVE, HOOD, MEAT GRINDER, MICROWAVE, OIL HEATER, OWEN, REFRIGERATOR, STEAM IRON, TV, VACUUM CLEANER, WASHING MACHINE, WATER DISPENSER, BLENDER, CHOPPER, GRILL, HAIR DRYER, KETTLE, MIXER, RICE COOKER, STYLER, DRYER

        var itemGroupsEnglish = new Dictionary<string, int>
        {
            { "AIR CONDITIONER", 1 },
            { "DISHWASHER", 2 },
            { "FAN", 3 },
            { "FREEZER", 4 },
            { "GAS HOBS", 5 },
            { "GAS STOVE", 6 },
            { "HOOD", 7 },
            { "MEAT GRINDER", 8 },
            { "MICROWAVE", 9 },
            { "OIL HEATER", 10 },
            { "OWEN", 11 },
            { "REFRIGERATOR", 12 },
            { "STEAM IRON", 13 },
            { "TV", 14 },
            { "VACUUM CLEANER", 15 },
            { "WASHING MACHINE", 16 },
            { "WATER DISPENSER", 17 },
            { "BLENDER", 18 },
            { "CHOPPER", 19 },
            { "GRILL", 20 },
            { "HAIR DRYER", 21 },
            { "KETTLE", 22 },
            { "MIXER", 23 },
            { "RICE COOKER", 24 },
            { "STYLER", 25 },
            { "DRYER", 26 }
        };


        var worksheet = workbook.Worksheet(1);

        var items = new List<Item>();

        for (var row = 2; ; row++)
        {
            var paymentDateCell = worksheet.Cell(row, "A");
            if (paymentDateCell.IsEmpty())
                break;

            var item = new Item
            {
                Code = GenerateNextCode(),
                ItemType = EItemType.Product,
                GroupId = itemGroupsEnglish.SingleOrDefault(x => x.Key == worksheet.Cell(row, "A").GetValue<string>()).Value,
                //ItemModel = worksheet.Cell(row, "B").GetValue<string>(),
                BrandId = itemBrands.SingleOrDefault(x => x!.Name == worksheet.Cell(row, "C").GetValue<string>())?.Id,
                Price = 0,
                Currency = ECurrency.UZS,
                MinQuantity = 1,
                SerialNumber = ""
            };

            items.Add(item);
        }

        var result = await CreateRangeAsync(items, cancellationToken);

        if (!result)
            throw new Exception("Failed to import items from Excel file.");

        return true;
    }

    public async Task CreateDefaultBrandModels(CancellationToken cancellationToken = default)
    {
        var hasChanges = false;

        var brands = await dbContext.ItemBrands
            .Include(entity => entity.ItemModels)
            .ToListAsync(cancellationToken);

        var items = await dbContext.Items
            .Include(entity => entity.ItemModel)
            .Include(entity => entity.Brand)
            .ToListAsync(cancellationToken);
        var itemModels = await dbContext.ItemModels.ToListAsync(cancellationToken);

        var createdModels = new List<ItemModel>();

        foreach (var item in items)
        {
            var brand = item.Brand;

            if (brand == null)
                continue;

            if (item.Model is not null && item.ItemModel is null)
            {
                var model = itemModels.FirstOrDefault(entity => entity.BrandId == brand.Id && entity.Name == item.Model);
                    
                if (model is null)
                {
                    model = new ItemModel { BrandId = brand.Id, Name = item.Model };
                    createdModels.Add(model);
                    itemModels.Add(model);
                }

                item.ItemModel = model;
                hasChanges = true;
            }
        }

        await dbContext.AddRangeAsync(createdModels);

        if (hasChanges)
            await dbContext.SaveChangesAsync(cancellationToken);
    }
    private string GenerateNextCode()
    {
        _currentCodeNumber++;
        return $"T-{_currentCodeNumber:D5}";
    }
}