using AutoMapper;
using Darian.Service.Application.DTOs.Invoices;
using Darian.Service.Domain.Entities.Invoices;

namespace Darian.Service.Infrastructure.Mappers.Invoices;

public class InvoicesMapper : Profile
{
    public InvoicesMapper()
    {
        CreateMap<Invoice, InvoiceCreateDto>().ReverseMap();
        CreateMap<Invoice, InvoiceUpdateDto>().ReverseMap();
        CreateMap<Invoice, InvoiceGetDto>()
            .ForMember(dest => dest.InvioceStatusName,
                opt => opt.MapFrom(src => src.InvoiceStatus != null ? src.InvoiceStatus.Name : null))
            .ForMember(dest => dest.FirstName,
                opt => opt.MapFrom(src => src.User != null ? src.User.FirstName : null))
            .ForMember(dest => dest.LastName,
                opt => opt.MapFrom(src => src.User != null ? src.User.LastName : null))
            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src => src.User != null ? src.User.UserName : null))
            .ForMember(dest => dest.RoleName,
                opt => opt.MapFrom(src => src.User != null && src.User.Role != null ? src.User.Role.Name : null))
            .ForMember(dest => dest.ClientName,
                opt => opt.MapFrom(src => src.Client.CardName))
            .ReverseMap();

        CreateMap<InvoiceLines, InvoiceLineCreateDto>().ReverseMap();
        CreateMap<InvoiceLines, InvoiceLineUpdateDto>().ReverseMap();
        CreateMap<InvoiceLines, InvoiceLineGetDto>()
            .ForMember(dest => dest.ItemGroup, opt => opt.MapFrom(src => src.Item.Group != null ? src.Item.Group.Name : string.Empty))
            .ForMember(dest => dest.ItemBrand, opt => opt.MapFrom(src => src.Item.Brand != null ? src.Item.Brand.Name : string.Empty))
            .ForMember(dest => dest.ItemModel, opt => opt.MapFrom(src => src.Item.ItemModel != null ? src.Item.ItemModel.Name : string.Empty))
            .ForMember(dest => dest.TypeOfGood, opt => opt.MapFrom(src => src.Item.TypeOfGood))
            .ReverseMap();
    }
}