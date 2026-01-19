namespace Darian.Service.Application.Filter;

public class RequestDraftFilter : FilterPagination
{
    public int? Id { get; set; }

    public int? ClientId { get; set; }
    public string? Client { get; set; }

    public int? ItemBrandId { get; set; }
    public string? ItemBrand { get; set; }

    public int? ItemGroupId { get; set; }
    public string? ItemGroup { get; set; }

    public string? ItemModel { get; set; }

    public int? RequestDraftStatusId { get; set; }
    public string? RequestDraftStatus { get; set; }

    // Comments
    public int? CommetId { get; set; }

    public string? Comment { get; set; }

    public int? CommentUserId { get; set; }
    public string? CommentUser { get; set; }
}
