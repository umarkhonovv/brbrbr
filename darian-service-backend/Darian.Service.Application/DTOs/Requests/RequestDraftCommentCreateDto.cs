namespace Darian.Service.Application.DTOs.Requests;

public class RequestDraftCommentCreateDto
{
    public string Comment { get; set; } = default!;

    public int UserId { get; set; }

    public int RequestDraftId { get; set; }
}
