using Darian.Service.Application.Common.CashExpenses.Commands;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashExpenses.CommandHandlers;

internal class CreateCashExpenseCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateCashExpenseCommand, CashExpenseGetDto>
{
    public async Task<CashExpenseGetDto> Handle(CreateCashExpenseCommand request, CancellationToken cancellationToken)
    {
        var account = await dbContext.CashAccounts.FirstOrDefaultAsync(entity => entity.Id == request.Dto.CashAccountId)
            ?? throw new InvalidOperationException($"Cash account is not found with ID '{request.Dto.CashAccountId}'");
        var expense = new CashExpense { CashAccount = account };

        await dbContext.AddAsync(expense, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new()
        {
            Id = expense.Id,
            Amount = expense.Amount,
            CashAccountId = expense.CashAccountId,
            CashAccountName = expense.CashAccount.AccountName
        };
    }
}