using System.Text.RegularExpressions;
using AutoMapper;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.Common.WriteOffs.Commands;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Application.DTOs.WriteOffs;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Writeoffs;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.WriteOffs.CommandHandlers;

public partial class WriteOffCreateCommandHandler(
    IWriteOffsService writeOffsService,
    IItemsService itemsService,
    IWarehousesService warehousesService,
    IBinLocationCellsService binLocationCellsService,
    IBinLocationsService binLocationsService,
    IWriteOffReasonsService writeOffReasonsService,
    IWriteOffStatusesService writeOffStatusesService,
    IItemWarehousesService itemWarehousesService,
    IMapper mapper) : ICommandHandler<CreateWriteOffCommand, WriteOff>
{
    public async Task<WriteOff> Handle(CreateWriteOffCommand request, CancellationToken cancellationToken)
    {
        // Validate input DTO
        if (request.WriteOffCreateDto == null)
            throw new ArgumentNullException(nameof(request.WriteOffCreateDto));

        // Parallelize independent service calls
        await ValidateEntitiesAsync(request.WriteOffCreateDto, cancellationToken);
        //await CheckItemAvailabilityAsync(request.WriteOffCreateDto, cancellationToken);

        // Map and prepare WriteOff entity
        var writeOff = mapper.Map<WriteOff>(request.WriteOffCreateDto);
        writeOff.CreatedTime = DateTime.UtcNow.AddHours(5); // Consider using ISystemClock for testability
        writeOff.Code = await GenerateNextCodeAsync(cancellationToken); // Added cancellation token support

        // Create and return result
        var result = await writeOffsService.CreateAsync(writeOff, cancellationToken)
                     ?? throw new InvalidOperationException("Failed to create write-off.");

        return result;
    }

    private async Task ValidateEntitiesAsync(WriteOffCreateDto dto, CancellationToken cancellationToken)
    {
        var item = await itemsService.GetByIdAsync(dto.ItemId, cancellationToken);

        var warehouse = dto.WarehouseId is null or 0
            ? null
            : await warehousesService.GetByIdAsync((int)dto.WarehouseId, cancellationToken)
              ?? throw new ArgumentException($"Warehouse with ID {dto.WarehouseId} not found.");
        
        var binLocation = dto.BinLocationId.HasValue && dto.BinLocationId != 0
            ? await binLocationsService.GetByIdAsync(dto.BinLocationId.Value, cancellationToken)
            : null;

        var binLocationCell = dto.BinLocationCellId.HasValue && dto.BinLocationCellId != 0
            ? await binLocationCellsService.GetByIdAsync(dto.BinLocationCellId.Value, cancellationToken)
            : null;

      
        var writeOffReason = await writeOffReasonsService.GetByIdAsync(dto.WriteOffReasonId, cancellationToken);
        var writeOffStatus = await writeOffStatusesService.GetStatusByIdAsync(dto.WriteOffStatusId, cancellationToken);

        // Validate results
        if (item == null)
            throw new ArgumentException($"Item with ID {dto.ItemId} not found.");

        if (dto.BinLocationId.HasValue && warehouse != null && (binLocation == null || binLocation.WarehouseId != warehouse.Id))
            throw new ArgumentException($"Bin Location with ID {dto.BinLocationId} not found in Warehouse with ID {dto.WarehouseId}.");

        if (dto.BinLocationCellId.HasValue && binLocation is not null &&  (binLocationCell == null || binLocation.Id != binLocationCell.BinLocationId))
            throw new ArgumentException($"Bin Location Cell with ID {dto.BinLocationCellId} not found in Bin Location with ID {dto.BinLocationId}.");

        if (writeOffReason == null)
            throw new ArgumentException($"Write-Off Reason with ID {dto.WriteOffReasonId} not found.");

        if (writeOffStatus == null)
            throw new ArgumentException($"Write-Off Status with ID {dto.WriteOffStatusId} not found.");
    }


    private async Task CheckItemAvailabilityAsync(WriteOffCreateDto writeOffCreateDto, CancellationToken cancellationToken)
    {
        var existingItem = await itemWarehousesService.Get(x =>
                x.WarehouseId == writeOffCreateDto.WarehouseId &&
                (writeOffCreateDto.BinLocationId == null || x.BinLocationId == writeOffCreateDto.BinLocationId) &&
                (writeOffCreateDto.BinLocationCellId == null || writeOffCreateDto.BinLocationCellId == x.BinLocationCellId))
            .FirstOrDefaultAsync(cancellationToken);

        if (existingItem is null)
            throw new ArgumentException($"Omborda (id:{writeOffCreateDto.WarehouseId}) tovar (id: {writeOffCreateDto.ItemId}) mavjud emas.");


        if (existingItem.OnHand < writeOffCreateDto.Quantity)
            throw new ArgumentException(
                $"Ombor (id:{writeOffCreateDto.WarehouseId})da hisobdan chiqariladigan tovar(id: {writeOffCreateDto.ItemId})  yetarli emas. \n" +
                $"Jami: {writeOffCreateDto.Quantity}, Omborda mavjud: {existingItem.OnHand}");
    }

    private async Task<string> GenerateNextCodeAsync(CancellationToken cancellationToken)
    {
        var lastCard = await writeOffsService.Get()
            .OrderByDescending(c => c.Code)
            .Select(c => c.Code)
            .FirstOrDefaultAsync(cancellationToken);

        var nextNumber = 1;

        if (!string.IsNullOrEmpty(lastCard) && MyRegex().IsMatch(lastCard))
            nextNumber = int.Parse(lastCard.Substring(2)) + 1;

        return $"W-{nextNumber:D4}";
    }

    [GeneratedRegex(@"^W-\d{4}$")]
    private static partial Regex MyRegex();
}