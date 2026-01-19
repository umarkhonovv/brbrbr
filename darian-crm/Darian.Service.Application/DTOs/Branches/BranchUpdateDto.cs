namespace Darian.Service.Application.DTOs.Branches;

public class BranchUpdateDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int RegionId { get; set; }

    public string Manager { get; set; } = null!;
}