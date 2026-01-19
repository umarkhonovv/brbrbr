using Darian.Service.Domain.Entities.CashAccounts;
using System.Linq.Expressions;

namespace Darian.Service.Application.Common.CashAccounts.Services;

public interface ICashAccountService
{
    IQueryable<CashAccount> Get(Expression<Func<CashAccount, bool>>? predicate = null);

    Task<CashAccount?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<CashAccount> CreateAsync(CashAccount cashAccount, CancellationToken cancellationToken = default);

    Task<CashAccount> UpdateAsync(CashAccount cashAccount, CancellationToken cancellationToken = default);

    Task<CashAccount> DeleteAsync(int id, CancellationToken cancellationToken = default);
}