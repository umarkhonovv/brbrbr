namespace Darian.Service.Application.DTOs.Areas;

public class VillagesGetDto
{
    public int Id { get; set; }

    public long? SoatoId { get; set; }
    public int DistrictId { get; set; }
    public string? NameUz { get; set; }
    public string? NameOz { get; set; }
    public string? NameRu { get; set; }

}