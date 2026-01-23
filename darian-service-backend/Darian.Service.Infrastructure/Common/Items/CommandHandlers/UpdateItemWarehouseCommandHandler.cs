using AutoMapper;
using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Identity;
using Darian.Service.Infrastructure.Common.Identity.Services;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Items.CommandHandlers;

public class UpdateItemWarehouseCommandHandler(
    IUserContext userContext,
    ApplicationDbContext applicationDbContext) : ICommandHandler<UpdateItemWarehouseCommand, ItemWarehouseUpdateDto>
{
    public async Task<ItemWarehouseUpdateDto> Handle(UpdateItemWarehouseCommand request, CancellationToken cancellationToken)
    {
        var itemWarehouse = await applicationDbContext.ItemWarehouses.Where(iw => iw.Id == request.ItemWarehouseUpdateDto.Id)
            .Include(iw => iw.Assets)
            .FirstOrDefaultAsync(cancellationToken);

        if (itemWarehouse == null)
            throw new ArgumentException($"ItemWarehouse with ID {request.ItemWarehouseUpdateDto.Id} does not exist.");

        var log = new AuditLog
        {
            EntityId = itemWarehouse.Id,
            EntityType = nameof(ItemWarehouse),
            ModifiedTime = DateTimeOffset.UtcNow,
            ModifiedById = userContext.GetRequiredUserId(),
            OldValueJson = await GetChanges(itemWarehouse.Id, cancellationToken)
        };

        itemWarehouse.MinimumStock = request.ItemWarehouseUpdateDto.MinimumStock;
        itemWarehouse.PictureId = request.ItemWarehouseUpdateDto.PictureId;

        UpdateAssets(itemWarehouse, request.ItemWarehouseUpdateDto.Assets ?? []);

        await applicationDbContext.SaveChangesAsync(cancellationToken);

        log.NewValueJson = await GetChanges(itemWarehouse.Id, cancellationToken);
        await applicationDbContext.AddAsync(log, cancellationToken);
        await applicationDbContext.SaveChangesAsync(cancellationToken);

        /*
        if (result == null)
            throw new InvalidOperationException("Failed to update ItemWarehouse.");
            */

        return request.ItemWarehouseUpdateDto;
    }

    private static void UpdateAssets(ItemWarehouse request, List<ItemWarehouseAssetUpdateDto> updatedAssets)
    {
        if (updatedAssets.Count == 0)
            return;

        var incomingAssetIds = updatedAssets.Where(a => a.Id > 0).Select(a => a.Id).ToHashSet();
        var newAssets = updatedAssets.Where(a => a.Id == 0).ToList();

        var assetsToRemove = request.Assets!.Where(a => !incomingAssetIds.Contains(a.Id)).ToList();
        foreach (var asset in assetsToRemove) request.Assets!.Remove(asset);

        foreach (var dto in updatedAssets.Where(a => a.Id > 0))
        {
            var existingAsset = request.Assets!.FirstOrDefault(a => a.Id == dto.Id);

            if (existingAsset != null)
                existingAsset.Key = dto.Key;
            else
                request.Assets!.Add(new ItemWarehouseAsset()
                {
                    Key = dto.Key,
                    ItemWarehouseId = request.Id
                });
        }

        foreach (var dto in newAssets)
            request.Assets!.Add(new ItemWarehouseAsset()
            {
                Key = dto.Key,
                ItemWarehouseId = request.Id
            });
    }


    private async Task<string> GetChanges(int id, CancellationToken cancellationToken = default)
    {
        var itemWarehouse = await applicationDbContext
            .Set<ItemWarehouse>()
            .AsNoTracking()
            .Where(entity => entity.Id == id)
            .Select(itemWarehouse => new ItemWarehouseGetDto
            {
                Id = itemWarehouse.Id,
                ItemId = itemWarehouse.ItemId,
                ItemName = itemWarehouse.Item.ItemModel != null ? itemWarehouse.Item.ItemModel.Name : null,
                ItemCode = itemWarehouse.Item.Code,
                ItemGroupId = itemWarehouse.Item.GroupId ?? null,
                ItemGroup = itemWarehouse.Item.GroupId != null
                    ? itemWarehouse.Item.Group!.Name
                    : null,
                ItemBrandId = itemWarehouse.Item.BrandId ?? null,
                ItemBrand = itemWarehouse.Item.BrandId != null
                    ? itemWarehouse.Item.Brand!.Name
                    : null,
                Price = itemWarehouse.Item.Price ?? 0,
                BatchNumber = itemWarehouse.BatchNumber,
                WarehouseId = itemWarehouse.WarehouseId,
                WarehouseName = itemWarehouse.Warehouse.Name,
                BinLocationId = itemWarehouse.BinLocationId,
                BinLocationName = itemWarehouse.BinLocationId != null
                    ? itemWarehouse.BinLocation!.Name
                    : null,
                BinLocationCellId = itemWarehouse.BinLocationCellId,
                BinLocationCellName = itemWarehouse.BinLocationCellId != null
                    ? itemWarehouse.BinLocationCell!.Name
                    : null,
                OnHand = itemWarehouse.OnHand,
                MinimumStock = itemWarehouse.MinimumStock,
                Assets = itemWarehouse.Assets,
                PictureId = itemWarehouse.PictureId
            })
            .FirstOrDefaultAsync(cancellationToken);

        var option = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true
        };
        var value = JsonSerializer.Serialize(itemWarehouse, option);

        return value;
    }
}