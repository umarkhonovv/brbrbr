using Darian.Service.Application.Common.Services.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Services.CommandHandlers;

internal class DeleteServiceGroupCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<DeleteServiceGroupCommand>
{
    public async Task Handle(DeleteServiceGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await dbContext.ServiceGroups
            .Include(entity => entity.Services)
            .FirstOrDefaultAsync(entity => entity.Id == request.Id)
            ?? throw new ArgumentNullException($"Service group is not found with ID '{request.Id}'.");

        if (group.Services.Any())
            throw new InvalidOperationException($"Cannot delete service group because it has related services. Delete them first.");

        dbContext.Remove(group);
        dbContext.SaveChanges();
    }
}
