using System.Linq.Expressions;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Domain.Entities.Writeoffs;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.WriteOffs.Services;

public class WriteOffReasonsService(IEntityRepositoryBase<WriteOffReason, ApplicationDbContext> repository) : IWriteOffReasonsService
{
    public IQueryable<WriteOffReason?> Get(Expression<Func<WriteOffReason, bool>>? predicate = null)
    {
        return repository.Get(predicate ?? (x => true));
    }

    public async Task<WriteOffReason?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public Task<WriteOffReason?> CreateAsync(WriteOffReason writeOffReason, CancellationToken cancellationToken)
    {
        return repository.CreateAsync(writeOffReason, cancellationToken: cancellationToken);
    }

    public Task<WriteOffReason?> UpdateAsync(WriteOffReason writeOffReason, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(WriteOffReason writeOffReason, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}