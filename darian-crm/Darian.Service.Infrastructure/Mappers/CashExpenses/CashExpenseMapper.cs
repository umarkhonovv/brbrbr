using AutoMapper;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Entities.CashExpenses;

namespace Darian.Service.Infrastructure.Mappers.CashExpenses;

public class CashExpenseMapper : Profile
{
    public CashExpenseMapper()
    {
        CreateMap<CashExpenseCreateDto, CashExpense>();
        CreateMap<CashExpenseLineCreateDto, CashExpenseLine>();

        CreateMap<CashExpense, CashExpenseGetDto>()
            .ForMember(entity => entity.CashAccountName,
                opt => opt.MapFrom(src => src.CashAccount == null ? null : src.CashAccount.AccountName))
            .ForMember(dest => dest.Lines,
                opt => opt.MapFrom(src => src.Lines));
        CreateMap<CashExpenseLine, CashExpenseLineGetDto>()
            .ForMember(dest => dest.FirstName, 
                opt => opt.MapFrom(src => src.CreateByUser != null ? src.CreateByUser.FirstName : null))
            .ForMember(dest => dest.LastName,
                opt => opt.MapFrom(src => src.CreateByUser != null ? src.CreateByUser.LastName : null))
            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src => src.CreateByUser != null ? src.CreateByUser.UserName : null))
            .ForMember(dest => dest.RoleName,
                opt => opt.MapFrom(src => src.CreateByUser != null && src.CreateByUser.Role != null ? src.CreateByUser.Role.Name : null));
    }
}