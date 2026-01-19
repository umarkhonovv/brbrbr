using Darian.Service.Application.DTOs.Tasks;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Tasks.Commands;

public class CreateTaskCommentCommand(TaskCommentCreateDto dto) : ICommand<TaskCommentGetDto>
{
    public TaskCommentCreateDto Dto { get; set; } = dto;
}
