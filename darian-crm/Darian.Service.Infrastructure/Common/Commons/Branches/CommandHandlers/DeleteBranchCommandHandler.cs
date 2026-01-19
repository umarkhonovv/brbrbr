using Darian.Service.Application.Common.Commons.Branches.Commands;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Branches.CommandHandlers;

public class DeleteBranchCommandHandler(ApplicationDbContext dbContext) : ICommandHandler<DeleteBranchCommand, bool>
{
    public async Task<bool> Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
    {
        var query = dbContext.Set<Branch>().Where(entity => entity.Id == request.Id);

        var branch = await query.FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException($"Worker is not exist with ID '{request.Id}'.");

        var worker = dbContext.Set<Worker>()
            .Any(entity => entity.BranchId == request.Id);
        if (worker)
            throw new InvalidOperationException("A worker is exists in this branch.");

        var user = dbContext.Set<User>()
            .Any(entity => entity.BranchId == request.Id);
        if (user)
            throw new InvalidOperationException("A user is exists in this branch.");

        var client = dbContext.Set<Warehouse>()
            .Any(entity => entity.BranchId == request.Id);
        if (client)
            throw new InvalidOperationException("A warehouse is exists in this branch.");

        var clientRequest = dbContext.Set<ClientRequest>()
            .Any(entity => entity.BranchId == request.Id);
        if (clientRequest)
            throw new InvalidOperationException("A client request is exists in this branch.");

        dbContext.Remove(branch);
        dbContext.SaveChanges();

        return branch is not null ? true : false;
    }
}