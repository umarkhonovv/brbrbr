namespace Darian.Service.Application.DTOs.Statistics;

public class RequestStatisticsByItemGetDto
{
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = default!;
    
    public int? ModelId { get; set; }
    public string? Model { get; set; }

    public int? GroupId { get; set; }
    public string? Group { get; set; }
    public int? BrandId { get; set; }
    public string? Brand { get; set; }

    public int RequestsQuantity { get; set; }
    public int OpenedCount { get; set; }
    public int ClosedCount { get; set; }
    public int OverDueCount { get; set; }

    public ICollection<RequestItemsStatLines> Stats { get; set; } = [];
    public ICollection<RequestStatisticsByItemByRequestTypeGetDtoLine> StatsByRequestType { get; set; } = [];
}