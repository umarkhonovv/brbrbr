using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Items;

namespace Darian.Service.Application.Common.Items.Commands;

public class CreateItemWarehouseCommand(ItemWarehouseCreateDto itemWarehouseCreateDto) : ICommand<ItemWarehouse>
{
    public ItemWarehouseCreateDto ItemWarehouseCreateDto { get; set; } = itemWarehouseCreateDto;
}