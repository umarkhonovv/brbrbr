using Darian.Service.Domain.Entities.Items;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Darian.Service.Infrastructure.BackgroundServices;

public class ItemModelBackgroundService(IServiceProvider serviceProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // 🔹 Step 1: Get distinct model+brand pairs from Items
        var modelBrandPairs = await dbContext.Items
            .Where(i => !string.IsNullOrEmpty(i.Model))
            .Select(i => new
            {
                Model = i.Model!.Trim(), i.BrandId
            })
            .Distinct()
            .ToListAsync(stoppingToken);

        if (!modelBrandPairs.Any())
            return;

        // 🔹 Step 2: Get already existing models
        var existingModels = await dbContext.ItemModels
            .Select(m => new { m.Name, m.BrandId })
            .ToListAsync(stoppingToken);

        // 🔹 Step 3: Insert new ItemModels
        var newModels = modelBrandPairs
            .Where(pair => !existingModels.Any(em =>
                em.Name.Equals(pair.Model, StringComparison.OrdinalIgnoreCase) &&
                em.BrandId == pair.BrandId))
            .Select(pair => new ItemModel
            {
                Name = pair.Model,
                BrandId = pair.BrandId
            })
            .ToList();

        if (newModels.Count != 0)
        {
            await dbContext.ItemModels.AddRangeAsync(newModels, stoppingToken);
            await dbContext.SaveChangesAsync(stoppingToken);
        }

        // 🔹 Step 4: Reload ItemModels for lookup
        var modelsDict = await dbContext.ItemModels
            .ToDictionaryAsync(
                m => new { Name = m.Name.Trim(), m.BrandId },
                m => m.Id,
                stoppingToken);

        // 🔹 Step 5: Update Items with ItemModelId
        var itemsToUpdate = await dbContext.Items
            .Where(i => !string.IsNullOrEmpty(i.Model) && i.ItemModelId == null)
            .ToListAsync(stoppingToken);

        foreach (var item in itemsToUpdate)
        {
            var key = new { Name = item.Model!.Trim(), item.BrandId };
            if (modelsDict.TryGetValue(key, out var modelId))
            {
                item.ItemModelId = modelId;
            }
        }

        if (itemsToUpdate.Count != 0)
        {
            await dbContext.SaveChangesAsync(stoppingToken);
        }
    }
}