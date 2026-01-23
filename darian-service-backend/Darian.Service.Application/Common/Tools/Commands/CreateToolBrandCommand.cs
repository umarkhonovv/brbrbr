using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tools;

namespace Darian.Service.Application.Common.Tools.Commands;

public class CreateToolBrandCommand(ToolBrandCreateDto dto) : ICommand<ToolBrandGetDto>
{
    public ToolBrandCreateDto Dto { get; set; } = dto;
}