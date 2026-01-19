using Darian.Service.Application.DTOs.CashAccountTransactions;
using Darian.Service.Domain.Entities.CashAccountTransactions;

namespace Darian.Service.Application.Common.CashTransactions.Services;

public interface ICashTransactionService
{
    Task AddLineAsync(CashAccountTransactionCreateDto line, bool saveChanges = true, CancellationToken cancellationToken = default);
    Task AddLineAsync(CashAccountTransactionLine line, bool saveChanges = true, CancellationToken cancellationToken = default);
}
