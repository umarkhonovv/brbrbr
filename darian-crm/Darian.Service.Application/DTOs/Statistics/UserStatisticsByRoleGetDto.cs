namespace Darian.Service.Application.DTOs.Statistics;

public class UserStatisticsByRoleGetDto
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = default!;

    public int UserCount { get; set; }
    public int AssignedCashCount { get; set; }
    public int AssignedWorkerCount { get; set; }

    public int ActiveUsersCount { get; set; }
    public int AssignedActiveCashCount { get; set; }
    public int AssignedActiveWorkerCount { get; set; }

    public int NotActiveUserCount { get; set; }
    public int AssignedNotActiveCashCount { get; set; }
    public int AssignedNotActiveWorkerCount { get; set; }
}
