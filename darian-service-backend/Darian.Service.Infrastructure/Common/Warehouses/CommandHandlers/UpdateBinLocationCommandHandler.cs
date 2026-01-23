using AutoMapper;
using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.DTOs.Branches;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Identity;
using Darian.Service.Infrastructure.Common.Identity.Services;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Warehouses.CommandHandlers;

public class UpdateBinLocationCommandHandler(
    IBinLocationsService binLocationsService,
    IWarehousesService warehousesService,
    ApplicationDbContext dbContext,
    IUserContext userContext,
    IMapper mapper
    )
    : ICommandHandler<UpdateBinLocationCommand, BinLocationUpdateDto>
{
    public async Task<BinLocationUpdateDto> Handle(UpdateBinLocationCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await warehousesService.GetByIdAsync(request.BinLocationUpdateDto.WarehouseId, cancellationToken);

        if (warehouse == null)
            throw new ArgumentException($"Warehouse with ID {request.BinLocationUpdateDto.WarehouseId} does not exist.");

        var binLocation = await binLocationsService.GetByIdAsync(request.BinLocationUpdateDto.Id, cancellationToken);

        if (binLocation == null)
            throw new ArgumentException($"Bin location with ID {request.BinLocationUpdateDto.Id} does not exist.");

        var log = new AuditLog
        {
            EntityId = binLocation.Id,
            EntityType = nameof(BinLocation),
            ModifiedTime = DateTimeOffset.UtcNow,
            ModifiedById = userContext.GetRequiredUserId(),
            OldValueJson = await GetChanges(binLocation.Id, cancellationToken)
        };

        binLocation.Name = request.BinLocationUpdateDto.Name;
        binLocation.WarehouseId = request.BinLocationUpdateDto.WarehouseId;

        var result = await binLocationsService.UpdateAsync(binLocation, cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to update bin location.");

        log.NewValueJson = await GetChanges(binLocation.Id, cancellationToken);
        await dbContext.Set<AuditLog>().AddAsync(log, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return request.BinLocationUpdateDto;
    }

    private async Task<string> GetChanges(int id, CancellationToken cancellationToken)
    {
        var binLocation = await dbContext
            .Set<BinLocation>()
            .AsNoTracking()
            .Where(entity => entity.Id == id)
            .Include(entity => entity.Warehouse)
            .FirstOrDefaultAsync(cancellationToken);

        var binLocationGetDto = new BinLocationGetDto
        {
            Id = binLocation!.Id,
            Name = binLocation.Name,
            Code = binLocation.Code,
            WarehouseId = binLocation.WarehouseId,
            WarehouseName = binLocation.WarehouseId != null
                    ? binLocation.Warehouse!.Name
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