using Darian.Service.Domain.Entities.Expenses;
using Darian.Service.Domain.Entities.Workers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Application.Common.Expenses.Service
{
    public interface IExpenseService
    {
        IQueryable<Expense> Get(Expression<Func<Expense, bool>>? predicate);

        Task<Expense?> GetByIdAsync(int id, CancellationToken cancellationToken);

        Task<Expense?> CreateAsync(Expense expense, CancellationToken cancellationToken);

        Task<Expense?> UpdateAsync(Expense expense, CancellationToken cancellationToken);
    }

}
