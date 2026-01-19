using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.CashExpenses.Commands;

public class CreateCashExpenseLineCommand(IEnumerable<CashExpenseLineCreateDto> dto) : ICommand<IEnumerable<CashExpenseLineGetDto>>
{
    public IEnumerable<CashExpenseLineCreateDto> Dto { get; set; } = dto;
}
