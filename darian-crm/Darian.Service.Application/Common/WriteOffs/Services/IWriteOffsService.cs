using System.Linq.Expressions;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Application.Common.WriteOffs.Services;

public interface IWriteOffsService
{
    IQueryable<WriteOff> Get(Expression<Func<WriteOff, bool>>? predicate = null);

    Task<WriteOff?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<WriteOff?> CreateAsync(WriteOff writeOff, CancellationToken cancellationToken);

    Task<WriteOff?> UpdateAsync(WriteOff writeOff, CancellationToken cancellationToken);

    Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(WriteOff writeOff, CancellationToken cancellationToken);
}