using Darian.Service.Application.Common.WriteOffs.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.WriteOffs.CommandHandlers;

internal class DeleteWriteOffCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<DeleteWriteOffCommand, bool>
{
    public async Task<bool> Handle(DeleteWriteOffCommand request, CancellationToken cancellationToken)
    {
        var query = dbContext.WriteOffs.Where(entity => entity.Id == request.Id);

        var writeOff = await query.FirstOrDefaultAsync(cancellationToken)
            ?? throw new ArgumentNullException($"Write off does not exist with ID '{request.Id}'.");

        dbContext.Remove(writeOff);
        await dbContext.SaveChangesAsync();

        return true;
    }
}