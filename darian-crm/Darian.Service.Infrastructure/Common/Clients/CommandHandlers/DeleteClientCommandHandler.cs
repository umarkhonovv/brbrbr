using Darian.Service.Application.Common.Clients.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Clients.CommandHandlers;

public class DeleteClientCommandHandler(ApplicationDbContext dbContext) : ICommandHandler<DeleteClientCommand, bool>
{
    public async Task<bool> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
    {
        var query = dbContext.Clients.Where(entity => entity.Id == request.Id);

        var client = await query.FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException($"Client is not exists with ID {request.Id}");

        var hasConnection = await query.AnyAsync(entity => entity.Requests.Count > 0
            || entity.Installments.Count > 0 || entity.WriteOffs.Count > 0 || entity.Invoices.Count > 0);

        if (hasConnection)
            throw new InvalidOperationException($"Client has relation with other tables with ID '{request.Id}'.");

        dbContext.Remove(client);
        dbContext.SaveChanges();

        return client is not null ? true : false;
    }
}