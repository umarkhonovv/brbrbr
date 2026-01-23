using AutoMapper;
using Darian.Service.Application.DTOs.Identity;
using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Infrastructure.Mappers.Identity;

public class UsersMapper : Profile
{
    public UsersMapper()
    {
        CreateMap<UserDto, User>().ReverseMap()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.Name))
            //WorkerId
            .ForMember(dest => dest.WorkerId, opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Id : (int?)null))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : null))
            .ForMember(dest => dest.BranchId, opt => opt.MapFrom(src => src.BranchId))
            .ReverseMap();
        CreateMap<User, UserCreateDto>().ReverseMap();
        CreateMap<User, UserGetDto>()
            .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Name))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.Name))
            .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : null))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedTime))
            .ForMember(dest => dest.WorkerId, opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Id : default))
            .ForMember(dest => dest.WorkerFullName, opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Name : default))
            .ForMember(dest => dest.CashAccountName,
                opt => opt.MapFrom(src => src.CashAccount != null ? src.CashAccount.AccountName : default))
            .ForMember(dest => dest.CashAccountBalance,
                opt => opt.MapFrom(src => src.CashAccount != null ? src.CashAccount.Balance : default));
    }
}