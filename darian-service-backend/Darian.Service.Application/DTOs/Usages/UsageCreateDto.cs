namespace Darian.Service.Application.DTOs.Usages;

public class UsageCreateDto
{
    public DateOnly DocDate { get; set; }
    
    public int? ClientRequestId { get; set; }
    
    public int? CreatedByUserId { get; set; }
    
    public List<UsageItemCreateDto> UsageItems { get; set; } = [];
}