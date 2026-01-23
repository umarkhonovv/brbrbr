using Darian.Service.Application.DTOs.Expenses;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Expenses.Queries
{
    public class GetExpensesQuery(ExpensesFilterModel filterModel) : IQuery<ExpenseGetDto>
    {
        public ExpensesFilterModel FilterModel { get; set; } = filterModel;
    }
}
