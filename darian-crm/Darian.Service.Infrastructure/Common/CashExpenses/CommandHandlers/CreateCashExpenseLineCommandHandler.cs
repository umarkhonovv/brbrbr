using AutoMapper;
using Darian.Service.Application.Common.CashExpenses.Commands;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashExpenses.CommandHandlers;

internal class CreateCashExpenseLineCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateCashExpenseLineCommand, IEnumerable<CashExpenseLineGetDto>>
{
    public async Task<IEnumerable<CashExpenseLineGetDto>> Handle(CreateCashExpenseLineCommand request, CancellationToken cancellationToken)
    {
        var lines = new List<CashExpenseLine>();

        await dbContext.Database.BeginTransactionAsync(cancellationToken);

        foreach (var lineDto in request.Dto)
        {
            var clientRequest = await dbContext.ClientRequests
                .Include(entity => entity.Worker)
                    .ThenInclude(entity => entity.CashAccount)
                .Include(entity => entity.ServiceEntity)
                .FirstOrDefaultAsync(entity => entity.Id == lineDto.RequestId)
                ?? throw new InvalidOperationException($"Request is not found with ID '{lineDto.RequestId}'.");

            var createByUser = await dbContext.Users
                .FirstOrDefaultAsync(entity => entity.Id == lineDto.CreateByUserId)
                ?? throw new InvalidOperationException($"User is not found with ID '{lineDto.CreateByUserId}'");

            var cashAccount = clientRequest.Worker.CashAccount
                ?? throw new InvalidOperationException($"Cash account is not bind for worker with ID '{clientRequest.Worker.Id}' in request with ID '{clientRequest.Id}'.");

            if (await dbContext.CashExpenseLines.AnyAsync(entity => entity.RequestId == lineDto.RequestId))
                continue;

            var expense = await dbContext.CashExpenses
                .FirstOrDefaultAsync(entity => entity.CashAccountId == cashAccount.Id);

            if (expense == null)
            {
                expense = new CashExpense() { Amount = 0, CashAccountId = cashAccount.Id, CashAccount = cashAccount };
                await dbContext.CashExpenses.AddAsync(expense, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            var line = mapper.Map<CashExpenseLine>(lineDto);
            line.Amount = clientRequest.ServiceEntity.Price is not null ? clientRequest.ServiceEntity.Price.Value : 0;
            line.Request = clientRequest;
            line.WorkerId = clientRequest.WorkerId;
            line.UserId = clientRequest.Worker.UserId;
            line.CreateByUser = createByUser;
            line.CashAccountBeforeBalance = cashAccount.Balance;
            cashAccount.Balance -= line.Amount;
            line.CashAccountAfterBalance = cashAccount.Balance;
            expense.Amount += line.Amount;
            line.CashExpense = expense;
            line.CashExpenseId = expense.Id;
            clientRequest.RequestStatusId = 7;
            dbContext.CashExpenseLines.Add(line);

            lines.Add(line);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        return mapper.Map<List<CashExpenseLineGetDto>>(lines);
    }
}