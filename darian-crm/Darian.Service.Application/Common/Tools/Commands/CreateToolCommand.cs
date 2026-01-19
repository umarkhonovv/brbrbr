using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tools.Commands;

public class CreateToolCommand(ToolCreateDto dto) : ICommand<ToolGetDto>
{
    public ToolCreateDto Dto { get; set; } = dto;
}