using Darian.Service.Application.Common.Expenses.Service;
using Darian.Service.Domain.Entities.Expenses;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Expenses.Service
{
    public class ExpenseService(
        IEntityRepositoryBase<Expense, ApplicationDbContext> repository,
        ApplicationDbContext applicationDbContext) : IExpenseService
    {
        public IQueryable<Expense> Get(Expression<Func<Expense, bool>>? predicate)
        {
            return applicationDbContext.Expenses
                .Include(x => x.Car)
                .Include(x => x.Assets) 
                .Where(predicate ?? (x => true));
        }

        public async Task<Expense?> CreateAsync(Expense expense, CancellationToken cancellationToken)
        {
            return await repository.CreateAsync(expense, cancellationToken: cancellationToken);
        }

        public async Task<Expense?> UpdateAsync(Expense expense, CancellationToken cancellationToken)
        {
            return await repository.UpdateAsync(expense, cancellationToken: cancellationToken);
        }

        public async Task<bool> DeleteByIdAsync(long id, CancellationToken cancellationToken)
        {
            return await repository.DeleteByIdAsync((int)id, cancellationToken: cancellationToken) is not null;
        }

        public async Task<Expense?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
        }
    }
}
