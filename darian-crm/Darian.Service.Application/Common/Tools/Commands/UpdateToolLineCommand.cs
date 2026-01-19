using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tools.Commands;

public class UpdateToolLineCommand(ToolLineUpdateDto dto) : ICommand<ToolLineGetDto>
{
    public ToolLineUpdateDto Dto { get; set; } = dto;
}