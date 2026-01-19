namespace Darian.Service.Application.DTOs.WriteOffs;

public class WriteOffUpdateDto
{
    public int Id { get; set; }

    public string WriteOffStatusName { get; set; } = null!;
    
    public string? AssetKey { get; set; }
}