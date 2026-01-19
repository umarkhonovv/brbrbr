using AutoMapper;
using Darian.Service.Application.Common.CashExpenses.Commands;
using Darian.Service.Application.DTOs.CashExpenses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashExpenses.CommandHandlers;

internal class UpdateCashExpenseLineCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateCashExpenseLineCommand, IEnumerable<CashExpenseLineGetDto>>
{
    public async Task<IEnumerable<CashExpenseLineGetDto>> Handle(UpdateCashExpenseLineCommand request, CancellationToken cancellationToken)
    {
        var lines = new List<CashExpenseLine>();

        await dbContext.Database.BeginTransactionAsync(cancellationToken);

        foreach(var lineDto in request.Dto)
        {
            var line = await dbContext.CashExpenseLines
                .Include(entity => entity.CashExpense)
                    .ThenInclude(entity => entity.CashAccount)
                .Include(entity => entity.Worker)
                    .ThenInclude(entity => entity.CashAccount)
                .FirstOrDefaultAsync(entity => entity.Id == lineDto.Id)
                ?? throw new InvalidOperationException($"Cash expense does not found with ID '{lineDto.Id}'");

            var difference = lineDto.Amount - line.Amount;

            line.Amount = lineDto.Amount;
            line.CashExpense.Amount += difference;
            if (line.Worker is not null && line.Worker.CashAccount is not null)
                line.Worker.CashAccount.Balance -= difference;

            lines.Add(line);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        return mapper.Map<List<CashExpenseLineGetDto>>(lines);
    }
}