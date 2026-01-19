using Darian.Service.Application.Common.Specifications.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Specifications.CommandHandlers;

public class DeleteSpecificationCommandHandler(ApplicationDbContext dbContext) : ICommandHandler<DeleteSpecificationCommand, bool>
{
    public async Task<bool> Handle(DeleteSpecificationCommand request, CancellationToken cancellationToken)
    {
        var existSpecification = await dbContext
            .Set<Specification>()
            .Where(entity => entity.Id == request.Id)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException($"The entity is not found with ID {request.Id}");

        await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.Set<Specification>().Remove(existSpecification);
        await dbContext
            .Set<SpecificationLine>()
            .Where(entity => entity.SpecificationId == existSpecification.Id)
            .ExecuteDeleteAsync(cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.Database.CommitTransactionAsync(cancellationToken);

        return true;
    }
}