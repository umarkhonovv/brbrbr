namespace Darian.Service.Application.DTOs.Requests;

public class RequestDraftCommentGetDto
{
    public int Id { get; set; }

    public string Comment { get; set; } = default!;

    public string? PostTime { get; set; }

    public int UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string? LastName { get; set; }
    public string UserName { get; set; } = null!;

    public int RequestDraftId { get; set; }
}
