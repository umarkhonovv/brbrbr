namespace Darian.Service.Application.DTOs.Workers;

public class WorkerGetDto
{
    public int Count { get; set; }

    public List<WorkersGetLines> Workers { get; set; } = [];
}

public class WorkersGetLines
{
    public int Id { get; set; }
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public int GroupId { get; set; }

    public string GroupName { get; set; } = null!;

    public int BranchId { get; set; }

    public string BranchName { get; set; } = null!;

    public string? Region { get; set; }

    public string? Status { get; set; }

    public int? CashAccountId { get; set; }
    public string? CashAccountName { get; set; }
    public decimal? CashAccountBalance { get; set; }
}