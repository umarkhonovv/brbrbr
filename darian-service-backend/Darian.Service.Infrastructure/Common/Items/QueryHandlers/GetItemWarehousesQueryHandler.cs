using Darian.Service.Application.Common.Items.Queries;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Items.QueryHandlers;

public class GetItemWarehousesQueryHandler(IItemWarehousesService itemWarehousesService)
    : IQueryHandler<GetItemWarehousesQuery, List<ItemWarehouseGetDto>>
{
    public Task<List<ItemWarehouseGetDto>> Handle(GetItemWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = itemWarehousesService.Get(predicate: null);

        if (request.FilterModel.Name is not null)
            query = query.Where(c => EF.Functions.ILike(c.Item.Code, $"%{request.FilterModel.Name}%")
                || (c.Item.ItemModel != null && EF.Functions.ILike(c.Item.ItemModel.Name, $"%{request.FilterModel.Name}%"))
                || (c.Item.Model != null && EF.Functions.ILike(c.Item.Model, $"%{request.FilterModel.Name}%"))
                || (c.Item.TypeOfGood != null && EF.Functions.ILike(c.Item.TypeOfGood, $"%{request.FilterModel.Name}%"))
                || (c.Item.Group != null && EF.Functions.ILike(c.Item.Group.Name, $"%{request.FilterModel.Name}%"))
                || (c.Item.Brand != null && EF.Functions.ILike(c.Item.Brand.Name, $"%{request.FilterModel.Name}%")));

        if (request.FilterModel.ItemId is not null)
            query = query.Where(entity => entity.ItemId == request.FilterModel.ItemId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ItemCode))
            query = query.Where(c => EF.Functions.ILike(c.Item.Code, $"%{request.FilterModel.ItemCode}%"));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ItemName))
            query = query.Where(c => EF.Functions.ILike(c.Item.ItemModel!.Name, $"%{request.FilterModel.ItemName}%")
                || (c.Item.ItemModel != null && EF.Functions.ILike(c.Item.ItemModel.Name, $"%{request.FilterModel.ItemName}%")));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.TypeOfGood))
            query = query.Where(entity => entity.Item.TypeOfGood != null
                && EF.Functions.ILike(entity.Item.TypeOfGood, $"%{request.FilterModel.TypeOfGood}%"));

        if (request.FilterModel.ItemGroupId != null)
            query = query.Where(c => c.Item.GroupId == request.FilterModel.ItemGroupId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ItemGroup))
            query = query.Where(c => c.Item.Group != null && EF.Functions.ILike(c.Item.Group.Name, $"%{request.FilterModel.ItemGroup}%"));

        if (request.FilterModel.ItemBrandId != null)
            query = query.Where(c => c.Item.BrandId == request.FilterModel.ItemBrandId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ItemBrand))
            query = query.Where(entity => entity.Item.Brand != null
                && EF.Functions.ILike(entity.Item.Brand.Name, $"%{request.FilterModel.ItemBrand}%"));

        if (request.FilterModel.WarehouseId != null)
            query = query.Where(c => c.WarehouseId == request.FilterModel.WarehouseId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.WarehouseName))
            query = query.Where(entity => EF.Functions.ILike(entity.Warehouse.Name, $"%{request.FilterModel.WarehouseName}%"));

        if (request.FilterModel.BinLocationId != null)
            query = query.Where(c => c.BinLocationId == request.FilterModel.BinLocationId || c.BinLocationCellId == request.FilterModel.BinLocationId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.BinLocationName))
            query = query.Where(c =>
                (c.BinLocation != null && EF.Functions.ILike(c.BinLocation.Name, $"%{request.FilterModel.BinLocationName}%"))
                || (c.BinLocationCell != null && EF.Functions.ILike(c.BinLocationCell.Name, $"%{request.FilterModel.BinLocationName}%")));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.BinLocationCode))
            query = query.Where(c =>
                (c.BinLocation != null && EF.Functions.ILike(c.BinLocation.Code, $"%{request.FilterModel.BinLocationCode}%"))
                || (c.BinLocationCell != null && EF.Functions.ILike(c.BinLocationCell.Code, $"%{request.FilterModel.BinLocationCode}%")));

        return query.OrderByDescending(x => x.Id)
            .Skip((request.FilterModel.Skip) * request.FilterModel.PageSize)
            .Take(request.FilterModel.PageSize)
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
                BrandName= itemWarehouse.Item.Brand != null ? itemWarehouse.Item.Brand.Name : "",
                TypeOfGood = itemWarehouse.Item.TypeOfGood,
                Group = itemWarehouse.Item.Group != null ? itemWarehouse.Item.Group.Name : "",
                ItemType = itemWarehouse.Item.ItemType,
                Model = itemWarehouse.Item.ItemModel != null ? itemWarehouse.Item.ItemModel.Name : "",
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
                PictureId = itemWarehouse.PictureId,
            })
            .ToListAsync(cancellationToken);
    }
}