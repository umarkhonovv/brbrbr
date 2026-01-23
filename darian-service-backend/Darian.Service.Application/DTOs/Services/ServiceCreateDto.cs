namespace Darian.Service.Application.DTOs.Services;

public class ServiceCreateDto
{
    public string? Name { get; set; }

    public int ServiceTypeId { get; set; }

    public int ServiceGroupId { get; set; }

    public decimal? Price { get; set; }
}