using Darian.Service.Application.Common.CashTransactions.Services;
using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Domain.Entities.CashAccounts;
using Darian.Service.Domain.Entities.CashAccountTransactions;
using Darian.Service.Domain.Enums;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.CashAccountTransactions.Services;

public class CashAccountTransactionService(
    IUserContext userContext,
    ApplicationDbContext dbContext
    ) : ICashTransactionService
{
    public async Task AddLineAsync(CashAccountTransactionCreateDto line, bool saveChanges = true, CancellationToken cancellationToken = default)
    {
        var transaction = await dbContext.CashAccountTransactions
            .Include(entity => entity.CashAccount)
            .FirstOrDefaultAsync(entity => entity.CashAccountId == line.CashAccountId, cancellationToken);

        var transactionLine = new CashAccountTransactionLine()
        {
            TransactionType = line.TransactionType,
            SourceTypeId = line.SourceTypeId,
            SourceType = line.SourceType,
            Amount = line.Amount,
            UserId = line.UserId,
            CreatedById = userContext.GetRequiredUserId(),
        };

        CashAccount cashAccount;

        if (transaction is not null)
        {
            cashAccount = transaction.CashAccount;

            transactionLine.BalanceBefore = cashAccount.Balance;
            cashAccount.Balance = line.TransactionType == ETransactionType.InFlow
                ? cashAccount.Balance += line.Amount
                : cashAccount.Balance -= line.Amount;
            transactionLine.BalanceAfter = cashAccount.Balance;

            transaction.Lines.Add(transactionLine);
            
            if (saveChanges)
                await dbContext.SaveChangesAsync(cancellationToken);

            return;
        }

        cashAccount = await dbContext.CashAccounts.FirstOrDefaultAsync(entity => entity.Id == line.CashAccountId)
            ?? throw new ArgumentNullException($"Cash account is not found with ID '{line.CashAccountId}'.");

        transaction = new CashAccountTransaction { CashAccount = cashAccount };

        transactionLine.BalanceBefore = cashAccount.Balance;
        cashAccount.Balance = line.TransactionType == ETransactionType.InFlow
            ? cashAccount.Balance += line.Amount
            : cashAccount.Balance -= line.Amount;
        transactionLine.BalanceAfter = cashAccount.Balance;

        transaction.Lines.Add(transactionLine);

        await dbContext.CashAccountTransactions.AddAsync(transaction);

        if (saveChanges)
            await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task AddLineAsync(CashAccountTransactionLine line, bool saveChanges = true, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
