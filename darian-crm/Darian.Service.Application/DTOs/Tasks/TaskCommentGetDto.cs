namespace Darian.Service.Application.DTOs.Tasks;

public class TaskCommentGetDto
{
    public int Id { get; set; }

    public string Comment { get; set; } = default!;

    public string PostTime { get; set; } = default!;

    public int UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string? LastName { get; set; }
    public string UserName { get; set; } = null!;

    public int TaskId { get; set; }
}
