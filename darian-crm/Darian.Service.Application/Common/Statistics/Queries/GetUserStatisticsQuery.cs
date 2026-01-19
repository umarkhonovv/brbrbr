using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Statistics.Queries;

public class GetUserStatisticsQuery : IQuery<UserStatisticsGetDto>
{
    public int? UserId { get; set; }
    public int? RoleId { get; set; }
    public int? StatusId { get; set; }
    public int? BranchId { get; set; }
    public int? CashAccountId { get; set; }

    public string? Name { get; set; }
}
