using Darian.Service.Application.DTOs.Auditables;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Clients;

public class ClientGetDto
{
    public int Count { get; set; }
    
    public List<ClientGetLines> Clients { get; set; } = [];
}

public class ClientGetLines //: AuditableDto
{
    public int Id { get; set; }
    
    public string CardCode { get; set; } = null!;

    public string CardName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string? AccountPhone { get; set; }

    public string? PhoneNumber1 { get; set; }
    
    public string? PhoneNumber2 { get; set; }
    
    public string? PhoneNumber3 { get; set; }
    
    public int RegionId { get; set; }
    
    public string? Region { get; set; }
    
    public int DistrictId { get; set; }
    
    public string? District { get; set; }
    
    public int? VillageId { get; set; }
    
    public string? Village { get; set; }
    
    public string Address { get; set; } = null!;

    public int GroupId { get; set; }

    public string? TelegramId { get; set; }

    public ECardType CardType { get; set; }
    
    public string? GroupName { get; set; }
    
    public DateTimeOffset CreatedTime { get; set; }
    
    public DateTimeOffset? ModifiedTime { get; set; }
}