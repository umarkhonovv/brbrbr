using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tasks.Commands;

public class UpdateTaskCommand(TaskUpdateDto dto) : ICommand<TaskGetDto>
{
    public TaskUpdateDto Dto { get; set; } = dto;
}
