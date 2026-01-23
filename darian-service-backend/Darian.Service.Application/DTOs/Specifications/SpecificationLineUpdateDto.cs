namespace Darian.Service.Application.DTOs.Specifications;

public class SpecificationLineUpdateDto
{
    public int Id { get; set; }

    public decimal Quantity { get; set; }

    public int ItemId { get; set; }
}