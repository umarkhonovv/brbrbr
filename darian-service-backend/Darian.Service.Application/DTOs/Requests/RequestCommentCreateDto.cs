namespace Darian.Service.Application.DTOs.Requests;

public class RequestCommentCreateDto
{
    public string Comment { get; set; } = default!;

    public int UserId { get; set; }

    public int RequestId { get; set; }
}
