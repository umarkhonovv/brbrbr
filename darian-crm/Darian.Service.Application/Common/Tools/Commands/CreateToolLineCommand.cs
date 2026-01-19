using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tools.Commands;

public class CreateToolLineCommand(ToolLineCreateDto dto): ICommand<ToolLineGetDto>
{
    public ToolLineCreateDto Dto { get; set; } = dto;
}