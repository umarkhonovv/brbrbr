namespace Darian.Service.Application.DTOs.Usages;

public class UsagesGetDto
{
    public int Id { get; set; }
    
    public DateOnly DocDate { get; set; }
    
    public int? ClientRequestId { get; set; }
    
    public int? CreatedByUserId { get; set; }
    
    public List<UsageItemGetDto> UsageItems { get; set; } = [];
}