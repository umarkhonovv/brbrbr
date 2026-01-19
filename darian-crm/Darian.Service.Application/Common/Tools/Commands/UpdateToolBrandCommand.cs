using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tools.Commands;

public class UpdateToolBrandCommand(ToolBrandUpdateDto dto) : ICommand<ToolBrandGetDto>
{
    public ToolBrandUpdateDto Dto { get; set; } = dto;
}