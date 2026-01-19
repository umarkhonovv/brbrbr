using Darian.Service.Application.Common.Tasks.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tasks.CommandHandlers;

internal class DeleteTaskCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<DeleteTaskCommand>
{
    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await dbContext.Tasks
            .FirstOrDefaultAsync(entity => entity.Id == request.Id, cancellationToken)
            ?? throw new ArgumentNullException($"Task is not found with ID '{request.Id}'.");

        dbContext.Remove(task);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
