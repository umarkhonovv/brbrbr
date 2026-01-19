using AutoMapper;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Domain.Entities.Commons;

namespace Darian.Service.Infrastructure.Mappers.Branches;

public class BranchesMapper : Profile
{
    public BranchesMapper()
    {
        CreateMap<BranchCreateDto, Branch>().ReverseMap();
        CreateMap<Branch, BranchLines>()
            .ForMember(dest => dest.RegionName, opt => opt.MapFrom(src => src.Region.NameUz));
    }
}