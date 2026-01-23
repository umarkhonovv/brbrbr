using System.Linq.Expressions;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Domain.Entities.Writeoffs;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;

namespace Darian.Service.Infrastructure.Common.WriteOffs.Services;

public class WriteOffStatusesService(IEntityRepositoryBase<WriteOffStatus, ApplicationDbContext> repository, ApplicationDbContext dbContext)
    : IWriteOffStatusesService
{
    public IQueryable<WriteOffStatus> GetStatuses(Expression<Func<WriteOffStatus, bool>>? predicate = null)
    {
        return dbContext.WriteOffStatuses
            .Where(predicate ?? (_ => true));
    }


    public async Task<WriteOffStatus?> GetStatusByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken: cancellationToken);
    }

    public async Task<WriteOffStatus?> CreateStatusAsync(WriteOffStatus writeOffStatus, CancellationToken cancellationToken)
    {
        return await repository.CreateAsync(writeOffStatus, cancellationToken: cancellationToken);
    }

    public async Task<WriteOffStatus?> UpdateStatusAsync(WriteOffStatus writeOffStatus, CancellationToken cancellationToken)
    {
        return await repository.UpdateAsync(writeOffStatus, cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteStatusByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await repository.DeleteByIdAsync(id, cancellationToken: cancellationToken) is not null;
    }

    public async Task<bool> DeleteStatusAsync(WriteOffStatus writeOffStatus, CancellationToken cancellationToken)
    {
        return await repository.DeleteAsync(writeOffStatus, cancellationToken: cancellationToken) is not null;
    }
}