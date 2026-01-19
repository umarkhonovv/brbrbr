using Darian.Service.Application.DTOs.CashAccounts;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.CashAccounts.Commands;

public class UpdateCashAccountCommand(CashAccountUpdateDto dto) : ICommand<CashAccountUpdateDto>
{
    public CashAccountUpdateDto Dto { get; set; } = dto;
}