using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.CashExpenses.Commands;

public class UpdateCashExpenseLineCommand(IEnumerable<CashExpenseLineUpdateDto> dto) : ICommand<IEnumerable<CashExpenseLineGetDto>>
{
    public IEnumerable<CashExpenseLineUpdateDto> Dto { get; set; } = dto;
}