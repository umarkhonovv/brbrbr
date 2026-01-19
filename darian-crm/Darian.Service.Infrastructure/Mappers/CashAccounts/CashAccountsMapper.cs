using AutoMapper;
using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Domain.Entities.CashAccounts;

namespace Darian.Service.Infrastructure.Mappers.CashAccounts;

internal class CashAccountsMapper : Profile
{
    public CashAccountsMapper()
    {
        CreateMap<CashAccountCreateDto, CashAccount>();
        CreateMap<CashAccountUpdateDto, CashAccount>();
        CreateMap<CashAccount, CashAccountGetDto>()
            .ForMember(dest => dest.Users, opt => opt.MapFrom(src => src.Users))
            .ForMember(dest => dest.Workers, opt => opt.MapFrom(src => src.Workers))
            .ForMember(dest => dest.ExpenseAmount, opt => opt.MapFrom(src => (decimal?)(src.CashExpense == null ? null : src.CashExpense.Amount)));
    }
}