using AutoMapper;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Infrastructure.Mappers;

public class ItemsMapper : Profile
{
    public ItemsMapper()
    {
        CreateMap<Item, ItemCreateDto>().ReverseMap();
        CreateMap<ItemAsset, ItemAssetDto>().ReverseMap();
        CreateMap<ItemWarehouse, ItemWarehouseCreateDto>().ReverseMap();
        CreateMap<Item, ItemsGetDto>();
        CreateMap<ItemWarehouseAsset, ItemWarehouseAssetCreateDto>().ReverseMap();
    }
    
}