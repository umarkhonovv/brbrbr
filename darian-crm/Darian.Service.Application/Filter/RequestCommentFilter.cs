namespace Darian.Service.Application.Filter;

public class RequestCommentFilter : FilterPagination
{
    public int? Id { get; set; }

    public string? Comment { get; set; }

    public int? RequestId { get; set; }

    public int? UserId { get; set; }
    public string? User { get; set; }

}
