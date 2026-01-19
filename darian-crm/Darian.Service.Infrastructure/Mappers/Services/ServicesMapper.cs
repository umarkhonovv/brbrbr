using AutoMapper;
using Darian.Service.Application.DTOs.Services;
using Darian.Service.Domain.Entities.Services;

namespace Darian.Service.Infrastructure.Mappers.Services;

public class ServicesMapper : Profile
{
    public ServicesMapper()
    {
        CreateMap<ServiceEntity, ServiceCreateDto>().ReverseMap();
        CreateMap<ServiceEntity, ServiceUpdateDto>().ReverseMap();
    }
}