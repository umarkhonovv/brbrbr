namespace Darian.Service.Application.DTOs.Requests;

public class RequestDraftGetDto
{
    public int Id { get; set; }

    public int ClientId { get; set; }
    public string ClientCardName { get; set; } = default!;
    public string ClientCardCode { get; set; } = default!;
    public string ClientPhoneNumber { get; set; } = default!;
    public string ClientCardType { get; set; } = default!;
    public string ClientAddress { get; set; } = default!;
    public string? ClientAccountPhone { get; set; } = default!;

    public int? ItemGroupId { get; set; }
    public string? ItemGroup { get; set; }

    public int? ItemBrandId { get; set; }
    public string? ItemBrand { get; set; }

    public string? ItemModel { get; set; }

    public string? AccountPhone { get; set; }

    public string? CloseTime { get; set; }

    public int RequestDraftStatusId { get; set; }
    public string RequestDraftStatus { get; set; } = default!;
    public string? CreatedTime { get; set; }
    public ICollection<RequestDraftCommentGetDto> Comments { get; set; } = [];
}
