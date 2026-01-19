using AutoMapper;
using Darian.Service.Application.Common.Specifications.Commands;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Entities.Specifications;

namespace Darian.Service.Infrastructure.Mappers.Specifications;

public class SpecificationMapper : Profile
{
    public SpecificationMapper()
    {
        CreateMap<Specification, SpecificationGetDto>()
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Item.ItemModel != null ? src.Item.ItemModel.Name : null))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Item.Price))
            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Item.Code))
            .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src => src.Item.Id))
            .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.Item.BrandId))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Item.Brand != null ? src.Item.Brand.Name : null))
            .ForMember(dest => dest.TypeOfGood, opt => opt.MapFrom(src => src.Item.TypeOfGood))
            .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.Item.ItemType.ToString()))
            .ForMember(dest => dest.GroupId, opt => opt.MapFrom(src => src.Item.GroupId))
            .ForMember(dest => dest.Group, opt => opt.MapFrom(src => src.Item.Group != null ? src.Item.Group.Name : null))
            .ForMember(dest => dest.SerialNumber, opt => opt.MapFrom(src => src.Item.SerialNumber))
            .ForMember(dest => dest.BatchNumber, opt => opt.MapFrom(src => src.Item.BatchNumber))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Item.Currency.ToString()))
            .ForMember(dest => dest.SpecificationLine, opt => opt.MapFrom(src => src.Lines))
            .ForMember(dest => dest.Assets, opt => opt.MapFrom(src => src.Assets));
        
        CreateMap<SpecificationCreateDto, Specification>();
        CreateMap<SpecificationUpdateDto, Specification>();

        CreateMap<SpecificationLineCreateDto, SpecificationLine>();
        CreateMap<SpecificationLineUpdateDto, SpecificationLine>();
        CreateMap<SpecificationLine, SpecificationLineGetDto>()
            .ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Item.ItemModel != null ? src.Item.ItemModel.Name : null))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Item.Price))
            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Item.Code))
            .ForMember(dest => dest.ItemId, opt => opt.MapFrom(src => src.Item.Id))
            .ForMember(dest => dest.BrandId, opt => opt.MapFrom(src => src.Item.BrandId))
            .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Item.Brand != null ? src.Item.Brand.Name : null))
            .ForMember(dest => dest.TypeOfGood, opt => opt.MapFrom(src => src.Item.TypeOfGood))
            .ForMember(dest => dest.ItemType, opt => opt.MapFrom(src => src.Item.ItemType.ToString()))
            .ForMember(dest => dest.GroupId, opt => opt.MapFrom(src => src.Item.GroupId))
            .ForMember(dest => dest.Group, opt => opt.MapFrom(src => src.Item.Group != null ? src.Item.Group.Name : null))
            .ForMember(dest => dest.SerialNumber, opt => opt.MapFrom(src => src.Item.SerialNumber))
            .ForMember(dest => dest.BatchNumber, opt => opt.MapFrom(src => src.Item.BatchNumber))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Item.Currency.ToString()));
        
        CreateMap<SpecificationAssetCreateDto, SpecificationAsset>().ReverseMap();
    }
}