using Darian.Service.Application.Common.Workers.Commands;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Workers.CommandHandlers;

public class DeleteWorkerCommandHandler(ApplicationDbContext dbContext) : ICommandHandler<DeleteWorkerCommand, bool>
{
    public async Task<bool> Handle(DeleteWorkerCommand request, CancellationToken cancellationToken)
    {
        var query = dbContext.Workers.Where(entity => entity.Id == request.Id);

        var worker = await query.FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException($"Worker is not found with ID '{request.Id}'.");

        var hasRelation = await query.AnyAsync(entity => entity.CashExpenseLines.Count > 0
            || entity.WriteOffs.Count > 0 || entity.Requests.Count > 0 || entity.InventoryTransfers.Count > 0 || entity.CashAccountId != null);

        if (hasRelation)
            throw new InvalidOperationException($"Worker has relation with other tables with ID '{worker.Id}'.");

        dbContext.Remove(worker);
        dbContext.SaveChanges();

        return worker is not null ? true : false;
    }
}