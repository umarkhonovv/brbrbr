using Darian.Service.Application.DTOs;
using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Items.Commands;

public class CreateItemModelCommand(ItemModelCreateDto dto) : ICommand<CommonDto>
{
    public ItemModelCreateDto Dto { get; set; } = dto;
}