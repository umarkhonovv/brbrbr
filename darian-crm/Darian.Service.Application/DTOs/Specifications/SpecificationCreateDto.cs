namespace Darian.Service.Application.DTOs.Specifications;

public class SpecificationCreateDto
{
    public decimal Quantity { get; set; }

    public int ItemId { get; set; }

    public ICollection<SpecificationLineCreateDto> Lines { get; set; } = [];
    
    public ICollection<SpecificationAssetCreateDto> Assets { get; set; } = [];
}