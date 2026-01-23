namespace Darian.Service.Application.DTOs.Statistics;

public class InstallmentStatisticsByWorkerGetDtoLine
{
    public int UserId { get; set; }
    public string UserFirstName { get; set; } = null!;
    public string? UserLastName { get; set; }
    public string? UserEmail { get; set; }
    public string? UserPhoneNumber { get; set; }
    public int UserRoleId { get; set; }
    public string UserRole { get; set; } = null!;

    //public int? WorkerId { get; set; }
    //public string? WorkerCode { get; set; }
    //public string? WorkerName { get; set; }
    //public string? WorkerPhoneNumber { get; set; }
    //public int? WorkerGroupId { get; set; }
    //public string? WorkerGroup { get; set; }
    //public int? WorkerBranchId { get; set; }
    //public string? WorkerBranch { get; set; }
    //public string? WorkerRegion { get; set; }

    public int InstallmentCount { get; set; }
}
