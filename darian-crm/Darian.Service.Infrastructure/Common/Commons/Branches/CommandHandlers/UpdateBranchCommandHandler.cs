using System.Text.Json;
using System.Text.Json.Serialization;
using AutoMapper;
using Darian.Service.Application.Common.Commons.Branches.Commands;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Branches.CommandHandlers;

public class UpdateBranchCommandHandler(
    IBranchesService branchesService,
    IUserContext userContext,
    IMapper mapper,
    ApplicationDbContext dbContext)
    : ICommandHandler<UpdateBranchCommand, bool>
{
    public async Task<bool> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        var branchUpdateDto = request.BranchUpdateDto;

        var branch = await branchesService.GetByIdAsync(branchUpdateDto.Id, cancellationToken);

        if (branch is null)
            throw new ArgumentException($"Branch with ID {branchUpdateDto.Id} does not exist.");

        var log = new AuditLog
        {
            EntityId = request.BranchUpdateDto.Id,
            EntityType = nameof(Branch),
            ModifiedTime = DateTimeOffset.UtcNow,
            ModifiedById = userContext.GetRequiredUserId(),
            OldValueJson = await GetChanges(branchUpdateDto.Id, cancellationToken)
        };

        branch.Name = branchUpdateDto.Name;
        branch.Address = branchUpdateDto.Address;
        branch.Manager = branchUpdateDto.Manager;
        branch.RegionId = branchUpdateDto.RegionId;

        var result = await branchesService.UpdateAsync(branch, cancellationToken);

        if (result is null)
            throw new InvalidOperationException("Failed to update branch.");

        log.NewValueJson = await GetChanges(request.BranchUpdateDto.Id, cancellationToken);
        await dbContext.AuditLogs.AddAsync(log, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private async Task<string> GetChanges(int id, CancellationToken cancellationToken)
    {
        var branch = await dbContext
            .Set<Branch>()
            .AsNoTracking()
            .Where(entity => entity.Id == id)
            .Include(entity => entity.Region)
            .FirstOrDefaultAsync(cancellationToken);

        var branchDto = mapper.Map<BranchLines>(branch);
        var option = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true
        };
        var value = JsonSerializer.Serialize(branchDto, option);

        return value;
    }
}