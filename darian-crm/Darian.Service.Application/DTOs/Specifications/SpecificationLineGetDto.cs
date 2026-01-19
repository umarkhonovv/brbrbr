using Darian.Service.Application.DTOs.Item;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Application.DTOs.Specifications;

public class SpecificationLineGetDto
{
    public int Id { get; set; }
    
    public decimal Quantity { get; set; }

    public int ItemId { get; set; }
    
    public string Code { get; set; } = null!;

    public EItemType ItemType { get; set; }

    public int? BrandId { get; set; }

    public string? BrandName { get; set; }

    public string? TypeOfGood { get; set; }
    
    public string? Model { get; set; } = null!;

    public decimal? Price { get; set; }

    public int? GroupId { get; set; }

    public string? Group { get; set; }

    public string? SerialNumber { get; set; }

    public string? BatchNumber { get; set; }

    public ECurrency? Currency { get; set; }
    
    public int? SpecificationId { get; set; }
}