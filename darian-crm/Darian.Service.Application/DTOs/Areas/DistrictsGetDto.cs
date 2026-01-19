namespace Darian.Service.Application.DTOs.Areas;

public class DistrictsGetDto
{
    public int Id { get; set; }

    public int RegionId { get; set; }
    public int? SoatoId { get; set; }
    public string? NameUz { get; set; }
    public string? NameOz { get; set; }
    public string? NameRu { get; set; }
}