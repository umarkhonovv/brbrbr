namespace Darian.Service.Application.DTOs.Services;

public class ServiceGetDto
{
    public int Count { get; set; }

    public List<ServiceGetLines> Services { get; set; } = [];
}

public class ServiceGetLines
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public int ServiceTypeId { get; set; }

    public string ServiceTypeName { get; set; } = null!;

    public int ServiceGroupId { get; set; }

    public string ServiceGroupName { get; set; } = null!;

    public decimal? Price { get; set; }

    public bool IsCanceled { get; set; }
}