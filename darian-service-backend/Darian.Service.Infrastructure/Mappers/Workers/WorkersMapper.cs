using AutoMapper;
using Darian.Service.Application.DTOs.Workers;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Infrastructure.Mappers.Workers;

public class WorkersMapper : Profile
{
    public WorkersMapper()
    {
        CreateMap<Worker, WorkerCreateDto>().ReverseMap();
        CreateMap<Worker, WorkerUpdateDto>().ReverseMap();

        CreateMap<Worker, WorkersGetLines>()
            .ForMember(dest => dest.GroupName,
                opt => opt.MapFrom(src => src.Group != null ? src.Group.Name : default))
            .ForMember(dest => dest.BranchName,
                opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : default))
            .ForMember(dest => dest.CashAccountName,
                opt => opt.MapFrom(src => src.CashAccount != null ? src.CashAccount.AccountName : default))
            .ForMember(dest => dest.CashAccountBalance,
                opt => opt.MapFrom(src => src.CashAccount != null ? src.CashAccount.Balance : default))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status != null ? src.Status : default));
    }
}