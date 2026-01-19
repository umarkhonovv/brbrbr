using AutoMapper;
using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Items.CommandHandlers;

public class UpdateItemCommandHandler(
    ApplicationDbContext applicationDbContext,
    IItemBrandsService itemBrandsService,
    IUserContext userContext,
    IMapper mapper
    ) : ICommandHandler<UpdateItemCommand, bool>
{
    public async Task<bool> Handle(UpdateItemCommand request, CancellationToken cancellationToken)
    {
        if (!request.ItemUpdateDto.BrandId.HasValue)
            throw new ArgumentNullException("Brand id is required.");

        var dto = request.ItemUpdateDto;

        var (item, brand) = await FetchEntitiesAsync(dto, cancellationToken);

        var log = new AuditLog
        {
            EntityId = item.Id,
            EntityType = nameof(Item),
            ModifiedTime = DateTimeOffset.UtcNow,
            ModifiedById = userContext.GetRequiredUserId(),
            OldValueJson = await GetChanges(item.Id, cancellationToken)
        };

        var model = (ItemModel?)default;
        if (!string.IsNullOrEmpty(request.ItemUpdateDto.Model))
        {
            model = await applicationDbContext.ItemModels.FirstOrDefaultAsync(entity => entity.BrandId == request.ItemUpdateDto.BrandId && entity.Name == request.ItemUpdateDto.Model, cancellationToken)
                ?? throw new InvalidOperationException($"Item model is not found with ID '{request.ItemUpdateDto.Model}'.");
        }
        else
        {
            model = await applicationDbContext.ItemModels.FirstOrDefaultAsync(entity => entity.BrandId == request.ItemUpdateDto.BrandId && entity.Name == "— — ", cancellationToken)
                ?? new ItemModel { BrandId = request.ItemUpdateDto.BrandId, Name = "— — " };
        }

        // Update item fields
        item.GroupId = dto.GroupId;
        item.BrandId = brand!.Id;
        item.ItemModel = model;
        item.Price = dto.Price;
        item.InstallmentPrice = dto.InstallmentPrice;
        item.Currency = dto.Currency;
        item.MinQuantity = dto.MinQuantity;
        item.TypeOfGood = dto.TypeOfGood;

        // Update assets with proper management
        UpdateAssets(item, dto.Assets);

        // Save all changes to the database
        await applicationDbContext.SaveChangesAsync(cancellationToken);

        log.NewValueJson = await GetChanges(item.Id, cancellationToken);
        await applicationDbContext.AddAsync(log, cancellationToken);
        await applicationDbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private async Task<(Item, ItemBrand?)> FetchEntitiesAsync(
        ItemUpdateDto dto, CancellationToken cancellationToken)
    {
        // Load item with assets included for proper tracking
        var item = await applicationDbContext.Items
            .Include(x => x.Assets)
            .Where(x => x.Id == dto.Id)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new ArgumentException($"Item with ID {dto.Id} not found");

        ItemBrand? brand = null;
        if (dto.BrandId.HasValue && dto.BrandId.Value != 0)
        {
            brand = await itemBrandsService.GetBrandByIdAsync(dto.BrandId.Value, cancellationToken)
                ?? throw new ArgumentException($"Brand with ID {dto.BrandId} not found");
        }

        return (item, brand);
    }

    private static void UpdateAssets(Item item, List<ItemAssetUpdateDto> updatedAssets)
    {
        // Get the IDs that should exist after update (existing assets have ID > 0)
        var incomingAssetIds = updatedAssets.Where(a => a.Id > 0).Select(a => a.Id).ToHashSet();
        var newAssets = updatedAssets.Where(a => a.Id == 0).ToList();

        // Remove assets that are not in the incoming list
        var assetsToRemove = item.Assets!.Where(a => !incomingAssetIds.Contains(a.Id)).ToList();
        foreach (var asset in assetsToRemove)
        {
            item.Assets!.Remove(asset);
        }

        // Update existing assets or add new ones if they don't exist
        foreach (var dto in updatedAssets.Where(a => a.Id > 0))
        {
            var existingAsset = item.Assets!.FirstOrDefault(a => a.Id == dto.Id);
            if (existingAsset != null)
            {
                // Update the existing tracked entity
                UpdateAssetProperties(existingAsset, dto);
            }
            else
            {
                // Asset with this ID doesn't exist, add it as new
                item.Assets!.Add(CreateNewAsset(dto, item.Id));
            }
        }

        // Add new assets (those with ID = 0)
        foreach (var dto in newAssets)
        {
            item.Assets!.Add(CreateNewAsset(dto, item.Id));
        }
    }

    private static void UpdateAssetProperties(ItemAsset existingAsset, ItemAssetUpdateDto dto)
    {
        // Update asset properties based on your ItemAsset entity
        existingAsset.Key = dto.Key;
    }

    private static ItemAsset CreateNewAsset(ItemAssetUpdateDto dto, int itemId)
    {
        return new ItemAsset
        {
            Key = dto.Key,
            ItemId = itemId
        };
    }

    private async Task<string> GetChanges(int id, CancellationToken cancellationToken = default)
    {
        var item = await applicationDbContext
            .Set<Item>()
            .AsNoTracking()
            .Where(entity => entity.Id == id)
            .Include(entity => entity.Brand)
            .Include(entity => entity.Group)
            .Include(entity => entity.UnitOfMeasure)
            .Include(entity => entity.Assets)
            .FirstOrDefaultAsync(cancellationToken);

        var branchDto = mapper.Map<ItemsGetDto>(item);
        var option = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true
        };
        var value = JsonSerializer.Serialize(branchDto, option);

        return value;
    }
}