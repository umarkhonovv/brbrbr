namespace Darian.Service.Application.DTOs;

public class CommonDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    
    public string? NameUz { get; set; } 
    
    public string? NameRu { get; set; }
}