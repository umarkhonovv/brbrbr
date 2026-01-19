namespace Darian.Service.Application.DTOs.Services;

public class ServiceUpdateDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ServiceTypeId { get; set; }

    public int ServiceGroupId { get; set; }

    public decimal? Price { get; set; }
}