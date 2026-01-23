using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tasks.Commands;

public class UpdateTaskStatusCommand(TaskStatusUpdateDto dto) : ICommand<TaskGetDto>
{
    public TaskStatusUpdateDto Dto { get; set; } = dto;
}
