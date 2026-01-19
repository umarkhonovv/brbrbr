using Darian.Service.Domain.Entities.Specifications;

namespace Darian.Service.Application.DTOs.Specifications;

public class SpecificationUpdateDto
{
    public int Id { get; set; }

    public decimal Quantity { get; set; }

    public int ItemId { get; set; }

    public ICollection<SpecificationLineUpdateDto> Lines { get; set; } = [];

    public ICollection<SpecificationAsset> Assets { get; set; } = [];
}