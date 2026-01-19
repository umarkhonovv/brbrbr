namespace Darian.Service.Application.DTOs.Tasks;

public class TaskCommentCreateDto
{
    public string Comment { get; set; } = default!;

    public int UserId { get; set; }

    public int TaskId { get; set; }
}
