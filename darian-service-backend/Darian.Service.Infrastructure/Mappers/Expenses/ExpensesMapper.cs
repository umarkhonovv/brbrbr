using AutoMapper;
using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Domain.Entities.Assets;
using Darian.Service.Domain.Entities.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Mappers.Expenses
{
    public class ExpenseMapper : Profile
    {
        public ExpenseMapper()
        {
            CreateMap<Expense, ExpenseCreateDto>();

            CreateMap<ExpenseCreateDto, Expense>()
                .ForMember(dest => dest.Assets, opt => opt.Ignore());

            CreateMap<Expense, ExpenseUpdateDto>().ReverseMap();

            CreateMap<ExpenseAssetCreateDto, Asset>();
            CreateMap<ExpenseAssetUpdateDto, Asset>().ReverseMap();
            CreateMap<Asset, ExpenseAssetGetDto>();

            CreateMap<Expense, ExpensesGetLines>()
                .ForMember(dest => dest.CarNumber,
                    opt => opt.MapFrom(src => src.Car != null ? src.Car.Number : default));
        }
    }
}
