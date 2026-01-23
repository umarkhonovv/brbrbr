namespace Darian.Service.Application.DTOs.Statistics;

public class UserStatisticsGetDto
{
    public int Count { get; set; }
    public int AssignedCashCount { get; set; }
    public int AssignedWorkerCount { get; set; }

    public int ActiveCount { get; set; }
    public int AssignedActiveCashCount { get; set; }
    public int AssignedActiveWorkerCount { get; set; }

    public int NotActiveCount { get; set; }
    public int AssignedNotActiveCashCount { get; set; }
    public int AssignedNotActiveWorkerCount { get; set; }

    public IEnumerable<UserStatisticsByRoleGetDto> Roles { get; set; } = [];
}
