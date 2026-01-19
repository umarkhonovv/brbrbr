using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.CashAccounts.Commands;

public class CreateCashAccountCommand(CashAccountCreateDto dto) : ICommand<CashAccountGetDto>
{
    public CashAccountCreateDto Dto { get; set; } = dto;
}