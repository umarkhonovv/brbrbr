using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetInstallmentStatisticsByWorkerQuery : Filter.Filter, IQuery<InstallmentStatisticsByWorkerGetDto>
{
    public int? UserId { get; set; }
    public string? UserName { get; set; }

    public int? WorkerId { get; set; }
    public string? WorkerName { get; set; }
    public string? WorkerCode { get; set; }

    public int? BranchId { get; set; }
    public string? BranchName { get; set; }

    public DateOnly? FromSalesDate { get; set; }
    public DateOnly? ToSalesDate { get; set; }
    public DateOnly? FromInstallationDate { get; set; }
    public DateOnly? ToInstallationDate { get; set; }
    public DateOnly? FromWarrantyDate { get; set; }
    public DateOnly? ToWarrantyDate { get; set; }

    public GetInstallmentStatisticsByWorkerQuery() => OrderBy = nameof(InstallmentStatisticsByWorkerGetDtoLine.InstallmentCount);
}