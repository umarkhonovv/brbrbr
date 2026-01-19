using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tools.Commands;

public class UpdateToolCommand(ToolUpdateDto dto) : ICommand<ToolGetDto> 
{
    public ToolUpdateDto Dto { get; set; } = dto;
}