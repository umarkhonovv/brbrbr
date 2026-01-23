using AutoMapper;
using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Domain.Entities.Clients;

namespace Darian.Service.Infrastructure.Mappers.Clients;

public class ClientsMapper : Profile
{
    public ClientsMapper()
    {
        CreateMap<ClientCreateDto, Client>().ReverseMap();
        CreateMap<ClientUpdateDto, Client>().ReverseMap();

        CreateMap<Client, ClientGetLines>()
            .ForMember(dest => dest.PhoneNumber1, opt => opt.MapFrom(src => src.PhoneNumber1 ?? ""))
            .ForMember(dest => dest.PhoneNumber2, opt => opt.MapFrom(src => src.PhoneNumber2 ?? string.Empty))
            .ForMember(dest => dest.PhoneNumber3, opt => opt.MapFrom(src => src.PhoneNumber3 ?? string.Empty))
            .ForMember(dest => dest.Region, opt => opt.MapFrom(src => src.Region.NameUz))
            .ForMember(dest => dest.District, opt => opt.MapFrom(src => src.District.NameUz))
            .ForMember(dest => dest.Village, opt => opt.MapFrom(src => src.Village != null ? src.Village.NameUz : string.Empty))
            .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.Group.Name));
    }
}