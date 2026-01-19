using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Application.Common.WriteOffs.Services;

public interface IWriteOffReasonsService
{
    IQueryable<WriteOffReason?> Get(Expression<Func<WriteOffReason, bool>>? predicate = null);

    Task<WriteOffReason?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<WriteOffReason?> CreateAsync(WriteOffReason writeOffReason, CancellationToken cancellationToken);

    Task<WriteOffReason?> UpdateAsync(WriteOffReason writeOffReason, CancellationToken cancellationToken);

    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(WriteOffReason writeOffReason, CancellationToken cancellationToken);
}