using Darian.Service.Application.Common.Warehouses.Commands;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Infrastructure.Common.Warehouses.CommandHandlers;

public class UpdateWarehouseCommandHandler(IWarehousesService warehousesService) : ICommandHandler<UpdateWarehouseCommand, WarehouseUpdateDto>
{
    public async Task<WarehouseUpdateDto> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await warehousesService.GetByIdAsync(request.WarehouseUpdateDto.Id, cancellationToken);

        if (warehouse == null)
            throw new KeyNotFoundException($"Warehouse with ID {request.WarehouseUpdateDto.Id} not found.");
        
        warehouse.Name = request.WarehouseUpdateDto.Name;
        warehouse.ModifiedTime = DateTime.UtcNow.AddHours(5);
        warehouse.BranchId = request.WarehouseUpdateDto.BranchId;
        
        await warehousesService.UpdateAsync(warehouse, cancellationToken);
        
        return request.WarehouseUpdateDto;
    }
}