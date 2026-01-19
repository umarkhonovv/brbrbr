using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Items.Commands;

public class UpdateItemCommand(ItemUpdateDto itemUpdateDto) : ICommand<bool>
{
    public ItemUpdateDto ItemUpdateDto { get; set; } = itemUpdateDto;
}