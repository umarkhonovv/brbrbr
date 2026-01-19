namespace Darian.Service.Application.DTOs.Branches;

public class BranchCreateDto
{
    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;
    
    public int RegionId { get; set; }
    
    public string Manager { get; set; } = null!;
}