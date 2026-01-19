using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Application.Common.Warehouses.Commands;

public class UpdateWarehouseCommand(WarehouseUpdateDto warehouseUpdateDto) : ICommand<WarehouseUpdateDto>
{
    public WarehouseUpdateDto WarehouseUpdateDto { get; set; } = warehouseUpdateDto;
}