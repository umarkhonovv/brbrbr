using Darian.Service.Application.Common.Items.Queries;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Items.QueryHandlers;

public class GetItemsQueryHandler(IItemsService itemsService) : IQueryHandler<GetItemsQuery, List<ItemsGetDto>>
{
    public async Task<List<ItemsGetDto>> Handle(GetItemsQuery request, CancellationToken cancellationToken)
    {
        var items = itemsService.Get();

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Model))
            items = items.Where(i => EF.Functions.ILike(i.Model, $"%{request.FilterModel.Model}%")
                                    || EF.Functions.ILike(i.ItemModel.Name, $"%{request.FilterModel.Model}%"));

        if (request.FilterModel.BrandId is not null && request.FilterModel.BrandId != 0)
            items = items.Where(i => i.BrandId == request.FilterModel.BrandId.Value);
        
        if (request.FilterModel.GroupId != 0 && request.FilterModel.GroupId is not null)
            items = items.Where(i => i.GroupId == request.FilterModel.GroupId);
            
        if (request.FilterModel.ItemType is not null)
            items = items.Where(i => i.ItemType == request.FilterModel.ItemType);
        
        // return with pagination 
            
        return await items
            .OrderByDescending(x => x.Id)
            .Skip(request.FilterModel.Skip * request.FilterModel.PageSize)
            .Take(request.FilterModel.PageSize)
            .Select(i => new ItemsGetDto
            {
                Id = i.Id,
                Code = i.Code,
                ItemType = i.ItemType,
                BrandId = i.BrandId,
                BrandName = i.Brand != null ? i.Brand.Name : "",
                TypeOfGood = i.TypeOfGood,
                ModelId = i.ItemModelId,
                Model = i.ItemModel != null ? i.ItemModel.Name : i.Model,
                Price = i.Price,
                Currency = i.Currency,
                MinQuantity = i.MinQuantity,
                GroupId = i.GroupId,
                Group = i.Group != null ? i.Group.Name : "",
                SerialNumber = i.SerialNumber,
                BatchNumber = i.BatchNumber,
                Assets = i.Assets!.ToList(),
                InstallmentPrice = i.InstallmentPrice,
            })
            .ToListAsync(cancellationToken);
    }
}