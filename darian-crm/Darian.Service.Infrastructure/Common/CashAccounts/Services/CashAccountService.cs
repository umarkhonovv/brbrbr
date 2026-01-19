using Darian.Service.Application.Common.CashAccounts.Services;
using Darian.Service.Domain.Entities.CashAccounts;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using System.Linq.Expressions;

namespace Darian.Service.Infrastructure.Common.CashAccounts.Services;

public class CashAccountService(
    IEntityRepositoryBase<CashAccount, ApplicationDbContext> repository
    ) : ICashAccountService
{
    public async Task<CashAccount> CreateAsync(CashAccount cashAccount, CancellationToken cancellationToken = default) =>
        (await repository.CreateAsync(cashAccount, cancellationToken: cancellationToken))!;

    public async Task<CashAccount> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        (await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken))!;

    public IQueryable<CashAccount> Get(Expression<Func<CashAccount, bool>>? predicate = null) =>
        repository.Get(predicate)!;

    public async Task<CashAccount?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await repository.GetByIdAsync(id, cancellationToken: cancellationToken);

    public async Task<CashAccount> UpdateAsync(CashAccount cashAccount, CancellationToken cancellationToken = default) =>
        await repository.UpdateAsync(cashAccount, cancellationToken: cancellationToken);
}