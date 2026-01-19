using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Clients;

public class ClientCreateDto
{
    public string CardName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string? AccountPhone { get; set; }

    public string? PhoneNumber1 { get; set; } 
    
    public string? PhoneNumber2 { get; set; }
    
    public string? PhoneNumber3 { get; set; }
    
    public ECardType CardType { get; set; }
    
    public int RegionId { get; set; }
    
    public int DistrictId { get; set; }
    
    public int? VillageId { get; set; }
    
    public int GroupId { get; set; }

    public string? TelegramId { get; set; }
}