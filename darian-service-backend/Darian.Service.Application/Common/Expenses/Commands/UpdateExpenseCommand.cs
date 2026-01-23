using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Domain.Common.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Expenses.Commands
{
    public class UpdateExpenseCommand(ExpenseUpdateDto expenseUpdateDto) : ICommand<bool>
    {
        public ExpenseUpdateDto ExpenseUpdateDto { get; set; } = expenseUpdateDto;
    }
}
