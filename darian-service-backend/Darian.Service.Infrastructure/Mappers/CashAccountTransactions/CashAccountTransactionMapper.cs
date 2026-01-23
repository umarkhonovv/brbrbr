using AutoMapper;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Domain.Entities.CashAccountTransactions;

namespace Darian.Service.Infrastructure.Mappers.CashAccountTransactions;

internal class CashAccountTransactionMapper : Profile
{
    public CashAccountTransactionMapper()
    {
        CreateMap<CashAccountTransactionLine, CashAccountTransactionGetDtoLine>()
            .AfterMap((src, dest) =>
            {
                dest.UserFirstName = src.User?.FirstName;
                dest.UserLastName = src.User?.LastName;
                dest.UserUserName = src.User?.UserName;
                dest.CreatedByFirstName = src.CreatedBy.FirstName;
                dest.CreatedByLastName = src.CreatedBy.LastName;
                dest.CreatedByUserName = src.CreatedBy.UserName;
            });

        CreateMap<CashAccountTransaction, CashAccountTransactionGetDto>()
            .AfterMap((src, dest) =>
            {
                dest.CashAccount = src.CashAccount.AccountName;
                dest.CashAccountBalance = src.CashAccount.Balance;
            });
    }
}
