using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Items.Commands;

public class UpdateItemWarehouseCommand(ItemWarehouseUpdateDto itemWarehouseUpdateDto) : ICommand<ItemWarehouseUpdateDto>
{
    public ItemWarehouseUpdateDto ItemWarehouseUpdateDto { get; set; } = itemWarehouseUpdateDto;
}