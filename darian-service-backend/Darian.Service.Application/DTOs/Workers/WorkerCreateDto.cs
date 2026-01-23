namespace Darian.Service.Application.DTOs.Workers;

public class WorkerCreateDto
{
    public string Name { get; set; } = null!;
    
    public string PhoneNumber { get; set; } = null!;

    public int GroupId { get; set; }

    public int BranchId { get; set; }
    
    public string? Region { get; set; }

    public string? Status { get; set; }

}