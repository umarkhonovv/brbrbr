namespace Darian.Service.Application.DTOs.Requests;

public class RequestDraftCreateDto
{
    public int ClientId { get; set; }

    public string? AccountPhone { get; set; }

    public int? ItemGroupId { get; set; }
    public int? ItemBrandId { get; set; }
    public string? ItemModel { get; set; }
}
