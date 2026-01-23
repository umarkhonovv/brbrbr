using Darian.Service.Application.DTOs.Cars;
using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Expenses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Expenses.Commands
{
    public class CreateExpenseCommand(ExpenseCreateDto expenseCreateDto) : ICommand<Expense>
    {
        public ExpenseCreateDto ExpenseCreateDto { get; set; } = expenseCreateDto;
    }
}
