using AutoMapper;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Entities.Assets;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Infrastructure.Mappers.InventoryTransfers;

public class InventoryTransferMapper : Profile
{
    public InventoryTransferMapper()
    {
        CreateMap<InventoryTransfer, InventoryTransferGetDto>()
            .ForMember(dest => dest.FromWarehouseName, opt => opt.MapFrom(src => src.FromWarehouse.Name))
            .ForMember(dest => dest.ToWarehouseName, opt => opt.MapFrom(src => src.ToWarehouse.Name))
            .ForMember(dest => dest.FromBinLocationName, opt => opt.MapFrom(src => src.FromBinLocation != null ? src.FromBinLocation.Name : null))
            .ForMember(dest => dest.ToBinLocationName, opt => opt.MapFrom(src => src.ToBinLocation != null ? src.ToBinLocation.Name : null))
            .ForMember(dest => dest.FromBinLocationCellName,
                opt => opt.MapFrom(src => src.FromBinLocationCell != null ? src.FromBinLocationCell.Name : null))
            .ForMember(dest => dest.ToBinLocationCellName,
                opt => opt.MapFrom(src => src.ToBinLocationCell != null ? src.ToBinLocationCell.Name : null))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.Name))
            .ForMember(dest => dest.StatusNameRu, opt => opt.MapFrom(src => src.Status.NameRu))
            .ForMember(dest => dest.StatusNameUz, opt => opt.MapFrom(src => src.Status.NameUz))
            .ForMember(dest => dest.WorkerName, opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Name : null))
            .ForMember(dest => dest.ReceiverName, opt => opt.MapFrom(src => src.Receiver != null ? src.Receiver.Name : null));

        CreateMap<InventoryTransferLine, InventoryTransferLineGetDto>()
            .ForMember(dest => dest.ItemCode, opt => opt.MapFrom(src => src.Item.Code))
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Item.ItemModel.Name))
            .ForMember(dest => dest.FromWarehouseName, opt => opt.MapFrom(src => src.FromWarehouse.Name))
            .ForMember(dest => dest.ToWarehouseName, opt => opt.MapFrom(src => src.ToWarehouse.Name))
            .ForMember(dest => dest.FromBinLocationName, opt => opt.MapFrom(src => src.FromBinLocation != null ? src.FromBinLocation.Name : null))
            .ForMember(dest => dest.ToBinLocationName, opt => opt.MapFrom(src => src.ToBinLocation != null ? src.ToBinLocation.Name : null))
            .ForMember(dest => dest.FromBinLocationCellName,
                opt => opt.MapFrom(src => src.FromBinLocationCell != null ? src.FromBinLocationCell.Name : null))
            .ForMember(dest => dest.ToBinLocationCellName,
                opt => opt.MapFrom(src => src.ToBinLocationCell != null ? src.ToBinLocationCell.Name : null))
            .ForMember(dest => dest.ItemGroupId, opt => opt.MapFrom(src => src.Item.GroupId))
            .ForMember(dest => dest.ItemBrandId, opt => opt.MapFrom(src => src.Item.BrandId))
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Item.ItemModel != null ? src.Item.ItemModel.Name : src.Item.Model))
            .ForMember(dest => dest.ItemGroup, opt => opt.MapFrom(src => src.Item.Group != null ? src.Item.Group.Name : null))
            .ForMember(dest => dest.ItemBrand, opt => opt.MapFrom(src => src.Item.Brand != null ? src.Item.Brand.Name : null))
            .ForMember(dest => dest.TypeOfGood, opt => opt.MapFrom(src => src.Item.TypeOfGood != null ? src.Item.TypeOfGood : null));

        CreateMap<Asset, InventoryTransferAssetGetDto>();
        CreateMap<RequestAssetKeys, InventoryTransferAssetGetDto>();

        CreateMap<InventoryTransferCreateDto, InventoryTransfer>()
            .ForMember(dest => dest.Assets, opt => opt.Ignore());

        CreateMap<InventoryTransferUpdateDto, InventoryTransfer>()
            .ForMember(dest => dest.Assets, opt => opt.Ignore());

        CreateMap<InventoryTransferAssetCreateDto, Asset>();
        CreateMap<InventoryTransferAssetUpdateDto, Asset>().ReverseMap();
        CreateMap<RequestAssetKeys, InventoryTransferAssetGetDto>();

        CreateMap<InventoryTransferLineCreateDto, InventoryTransferLine>();
        CreateMap<InventoryTransferLineUpdateDto, InventoryTransferLine>();

        CreateMap<Item, ItemsGetDto>();
    }
}