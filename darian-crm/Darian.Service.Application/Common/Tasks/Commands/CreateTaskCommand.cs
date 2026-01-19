using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tasks.Commands;

public class CreateTaskCommand(TaskCreateDto dto) : ICommand<TaskGetDto>
{
    public TaskCreateDto Dto { get; set; } = dto;
}
