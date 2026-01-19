using AutoMapper;
using Darian.Service.Application.Common.Items.Commands;
using Darian.Service.Application.Common.Items.Service;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Infrastructure.Common.Items.CommandHandlers;

public class CreateItemWarehouseCommandHandler(
    IItemWarehousesService itemWarehousesService,
    IBinLocationsService binLocationsService,
    IBinLocationCellsService binLocationCellsService,
    IWarehousesService warehousesService,
    IMapper mapper,
    IItemsService itemsService) : ICommandHandler<CreateItemWarehouseCommand, ItemWarehouse>
{
    public async Task<ItemWarehouse> Handle(CreateItemWarehouseCommand request, CancellationToken cancellationToken)
    {
        var item = await itemsService.GetByIdAsync(request.ItemWarehouseCreateDto.ItemId, cancellationToken);

        if (item == null)
            throw new ArgumentException($"Item with ID {request.ItemWarehouseCreateDto.ItemId} does not exist.");

        var warehouse = await warehousesService.GetByIdAsync(request.ItemWarehouseCreateDto.WarehouseId, cancellationToken);

        if (warehouse == null)
            throw new ArgumentException($"Warehouse with ID {request.ItemWarehouseCreateDto.WarehouseId} does not exist.");

        if (request.ItemWarehouseCreateDto.BinLocationId is not null)
        {
            var binLocation = await binLocationsService.GetByIdAsync((int)request.ItemWarehouseCreateDto.BinLocationId, cancellationToken);

            if (binLocation == null || binLocation.WarehouseId != request.ItemWarehouseCreateDto.WarehouseId)
                throw new ArgumentException(
                    $"BinLocation with ID {request.ItemWarehouseCreateDto.BinLocationId} does not exist or does not belong to the specified warehouse.");
        }

        if (request.ItemWarehouseCreateDto.BinLocationCellId is not null)
        {
            var binLocationCell =
                await binLocationCellsService.GetByIdAsync((int)request.ItemWarehouseCreateDto.BinLocationCellId, cancellationToken);

            if (binLocationCell == null || binLocationCell.BinLocationId != request.ItemWarehouseCreateDto.BinLocationId)
                throw new ArgumentException(
                    $"BinLocationCell with ID {request.ItemWarehouseCreateDto.BinLocationCellId} does not exist or does not belong to the specified BinLocation.");
        }

        var itemWarehouse = mapper.Map<ItemWarehouse>(request.ItemWarehouseCreateDto);


        //Check if the item already exists in the warehouse, if it does, throw an exception

        var existingItemWarehouse = itemWarehousesService.Get(iw => iw.ItemId == request.ItemWarehouseCreateDto.ItemId &&
                                                                    iw.WarehouseId == request.ItemWarehouseCreateDto.WarehouseId &&
                                                                    iw.BinLocationId == request.ItemWarehouseCreateDto.BinLocationId &&
                                                                    iw.BinLocationCellId == request.ItemWarehouseCreateDto.BinLocationCellId);

        if (existingItemWarehouse.Any())
            throw new ArgumentException($"Item with code {item.Code} already exists in the warehouse with code {warehouse.Code}.");
        

        var result = await itemWarehousesService.CreateAsync(itemWarehouse, cancellationToken);

        if (result == null)
            throw new InvalidOperationException("Failed to create ItemWarehouse.");


        return result;
    }
}