namespace Darian.Service.Application.DTOs.Clients;

public class ClientUpdateDto
{
    public int Id { get; set; } 

    public string CardName { get; set; } = null!;

    public string? AccountPhone { get; set; }

    public string PhoneNumber { get; set; } = null!;

    public string? PhoneNumber1 { get; set; }
    
    public string? PhoneNumber2 { get; set; }
    
    public string? PhoneNumber3 { get; set; }
    
    public int RegionId { get; set; }
    
    public int DistrictId { get; set; }
    
    public int? VillageId { get; set; }
    
    public string Address { get; set; } = null!;

    public int GroupId { get; set; }

    public string? TelegramId { get; set; }
}
