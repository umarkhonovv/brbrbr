using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.CashExpenses.Commands;

public class CreateCashExpenseCommand(CashExpenseCreateDto dto) : ICommand<CashExpenseGetDto>
{
    public CashExpenseCreateDto Dto { get; set; } = dto;
}