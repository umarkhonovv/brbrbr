using Darian.Service.Application.Common.Expenses.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Common.Expenses.CommandHandlers
{
    public class UpdateExpenseCommandHandler(
    ApplicationDbContext dbContext) : ICommandHandler<UpdateExpenseCommand, bool>
    {
        public async Task<bool> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
        {
            var dto = request.ExpenseUpdateDto;

            var expense = await dbContext.Expenses
                .Include(e => e.Assets)
                .FirstOrDefaultAsync(e => e.Id == dto.Id, cancellationToken);

            if (expense is null)
                throw new ArgumentException($"Expense record with ID {dto.Id} was not found.");

            expense.Amount = dto.Amount;
            expense.Comment = dto.Comment;

            foreach (var oldAsset in expense.Assets)
            {
                oldAsset.ExpenseId = null;
            }

            if (dto.Assets != null && dto.Assets.Any())
            {
                var assetKeys = dto.Assets.Select(a => a.Key).ToList();

                var newAssets = await dbContext.Assets
                    .Where(a => assetKeys.Contains(a.Key))
                    .ToListAsync(cancellationToken);

                foreach (var asset in newAssets)
                {
                    asset.ExpenseId = expense.Id;
                }
            }

            var result = await dbContext.SaveChangesAsync(cancellationToken);

            return result >= 0;
        }
    }
}
