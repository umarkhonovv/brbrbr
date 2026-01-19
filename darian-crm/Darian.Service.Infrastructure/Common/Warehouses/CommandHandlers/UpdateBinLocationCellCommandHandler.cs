using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Identity;
using Darian.Service.Infrastructure.Common.Identity.Services;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Warehouses.CommandHandlers;

public class UpdateBinLocationCellCommandHandler(
    IBinLocationCellsService binLocationCellsService,
    IBinLocationsService binLocationsService,
    IUserContext userContext,
    ApplicationDbContext dbContext
    )
    : ICommandHandler<UpdateBinLocationCellCommand, BinLocationCellUpdateDto>
{
    public async Task<BinLocationCellUpdateDto> Handle(UpdateBinLocationCellCommand request, CancellationToken cancellationToken)
    {
        var binLocationCell = await binLocationCellsService.GetByIdAsync(request.BinLocationUpdateDto.Id, cancellationToken);

        if (binLocationCell == null)
            throw new ArgumentException($"BinLocationCell with ID {request.BinLocationUpdateDto.Id} does not exist.");


        var binLocation = await binLocationsService.GetByIdAsync(request.BinLocationUpdateDto.BinLocationId, cancellationToken);

        if (binLocation == null)
            throw new ArgumentException($"BinLocation with ID {request.BinLocationUpdateDto.BinLocationId} does not exist.");

        var log = new AuditLog
        {
            EntityId = binLocationCell.Id,
            EntityType = nameof(BinLocationCell),
            ModifiedTime = DateTimeOffset.UtcNow,
            ModifiedById = userContext.GetRequiredUserId(),
            OldValueJson = await GetChanges(binLocationCell.Id, cancellationToken)
        };

        binLocationCell.Name = request.BinLocationUpdateDto.Name;
        binLocationCell.BinLocationId = request.BinLocationUpdateDto.BinLocationId;

        var result = await binLocationCellsService.UpdateAsync(binLocationCell, cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to update BinLocationCell.");

        log.NewValueJson = await GetChanges(binLocationCell.Id);
        await dbContext.Set<AuditLog>().AddAsync(log);
        await dbContext.SaveChangesAsync();

        return request.BinLocationUpdateDto;
    }

    private async Task<string> GetChanges(int id, CancellationToken cancellationToken = default)
    {
        var binLocation = await dbContext
            .Set<BinLocationCell>()
            .AsNoTracking()
            .Where(entity => entity.Id == id)
            .Include(entity => entity.BinLocation)
            .FirstOrDefaultAsync(cancellationToken);

        var binLocationGetDto = new BinLocationCellsGetDto
        {
            Id = binLocation!.Id,
            Name = binLocation.Name,
            Code = binLocation.Code,
            BinLocationId = binLocation.BinLocationId,
            BinLocationName = binLocation.BinLocationId != null
                    ? binLocation.BinLocation!.Name
                    : null
        };

        var option = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            WriteIndented = true
        };
        var value = JsonSerializer.Serialize(binLocationGetDto, option);

        return value;
    }
}