using AutoMapper;
using Darian.Service.Application.Common.CashExpenses.Commands;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashExpenses.CommandHandlers;

internal class UpdateCashExpenseCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateCashExpenseBalanceCommand, CashExpenseGetDto>
{
    public async Task<CashExpenseGetDto> Handle(UpdateCashExpenseBalanceCommand request, CancellationToken cancellationToken)
    {
        var expense = await dbContext.CashExpenses
            .Include(entity => entity.CashAccount)
            .Include(entity => entity.Lines)
            .FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id)
            ?? throw new InvalidOperationException($"Cash expese with ID '{request.Dto.Id} is not found.");

        var user = await dbContext.Users.FirstOrDefaultAsync(user => user.Id == request.Dto.CreateByUserId)
            ?? throw new InvalidOperationException($"User is not found ID '{request.Dto.CreateByUserId}'.");

        var line = new CashExpenseLine
        {
            Amount = request.Dto.ExpenseAmount,
            PostDate = request.Dto.PostDate,
            CashAccountBeforeBalance = expense.CashAccount.Balance,
        };
        line.CreateByUser = user;
        expense.Amount += request.Dto.ExpenseAmount;
        expense.CashAccount.Balance -= request.Dto.ExpenseAmount;
        line.CashAccountAfterBalance = expense.CashAccount.Balance;
        
        expense.Lines.Add(line);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<CashExpenseGetDto>(expense);
    }
}