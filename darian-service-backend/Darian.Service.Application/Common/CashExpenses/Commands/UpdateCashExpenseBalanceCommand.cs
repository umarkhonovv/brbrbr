using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.CashExpenses.Commands;

public class UpdateCashExpenseBalanceCommand(CashExpenseBalanceUpdateDto dto) : ICommand<CashExpenseGetDto>
{
    public CashExpenseBalanceUpdateDto Dto { get; set; } = dto;
}