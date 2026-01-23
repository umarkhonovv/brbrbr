using Darian.Service.Application.Common.Statistics.Queries;
using Darian.Service.Application.DTOs.Statistics;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

internal class GetUserStatisticsQueryHandler(
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetUserStatisticsQuery, UserStatisticsGetDto>
{
    //public async Task<UserStatisticsGetDto> Handle(GetUserStatisticsQuery request, CancellationToken cancellationToken)
    //{
    //    var statsData = await dbContext.Users
    //        .Include(u => u.Worker)
    //        .Include(u => u.Role)
    //        .Where(user => (request.UserId == null || user.Id == request.UserId)
    //            && (request.RoleId == null || user.RoleId == request.RoleId)
    //            && (request.BranchId == null || user.BranchId == request.BranchId)
    //            && (request.StatusId == null || user.StatusId == request.StatusId)
    //            && (request.CashAccountId == null || user.CashAccountId == request.CashAccountId)
    //            && (request.Name == null
    //                || EF.Functions.ILike(user.UserName, $"%{request.Name}%")
    //                || EF.Functions.ILike(user.FirstName, $"%{request.Name}%")
    //                || (user.LastName != null && EF.Functions.ILike(user.LastName, $"%{request.Name}%"))
    //                || (user.Email != null && EF.Functions.ILike(user.Email, $"%{request.Name}%"))
    //                || (user.PhoneNumber != null && EF.Functions.ILike(user.PhoneNumber, $"%{request.Name}%")))
    //        )
    //        .GroupBy(u => 1)
    //        .Select(g => new UserStatisticsGetDto
    //        {
    //            Count = g.Count(),
    //            AssignedCashCount = g.Count(u => u.CashAccountId != null),
    //            AssignedWorkerCount = g.Count(u => u.Worker != null),
    //            ActiveCount = g.Count(u => u.StatusId == 1),
    //            AssignedActiveCashCount = g.Count(u => u.CashAccountId != null && u.StatusId == 1),
    //            AssignedActiveWorkerCount = g.Count(u => u.StatusId == 1 && u.Worker != null),
    //            NotActiveCount = g.Count(u => u.StatusId == 2),
    //            AssignedNotActiveCashCount = g.Count(u => u.CashAccountId != null && u.StatusId == 2),
    //            AssignedNotActiveWorkerCount = g.Count(u => u.StatusId == 2 && u.Worker != null),
    //            Roles = g.GroupBy(u => new { u.Role.Id, u.Role.Name })
    //                    .Select(rg => new UserStatisticsByRoleGetDto
    //                    {
    //                        RoleId = rg.Key.Id,
    //                        RoleName = rg.Key.Name,
    //                        UserCount = rg.Count(),
    //                        AssignedCashCount = rg.Count(u => u.CashAccountId != null),
    //                        AssignedWorkerCount = rg.Count(u => u.Worker != null),
    //                        ActiveUsersCount = rg.Count(u => u.StatusId == 1),
    //                        AssignedActiveCashCount = rg.Count(u => u.CashAccountId != null && u.StatusId == 1),
    //                        AssignedActiveWorkerCount = rg.Count(u => u.StatusId == 1 && u.Worker != null),
    //                        NotActiveUserCount = rg.Count(u => u.StatusId == 2),
    //                        AssignedNotActiveCashCount= rg.Count(u => u.CashAccountId != null && u.StatusId == 2),
    //                        AssignedNotActiveWorkerCount = rg.Count(u => u.StatusId == 2 && u.Worker != null)
    //                    })
    //        })
    //        .FirstOrDefaultAsync(cancellationToken)
    //        ?? new ();


    //    return statsData;
    //}
    public async Task<UserStatisticsGetDto> Handle(GetUserStatisticsQuery request, CancellationToken cancellationToken)
    {
        var statsData = await dbContext.Users
            .Include(u => u.Worker)
            .Include(u => u.Role)
            .Where(user => (request.UserId == null || user.Id == request.UserId)
                && (request.RoleId == null || user.RoleId == request.RoleId)
                && (request.BranchId == null || user.BranchId == request.BranchId)
                && (request.StatusId == null || user.StatusId == request.StatusId)
                && (request.CashAccountId == null || user.CashAccountId == request.CashAccountId)
                && (request.Name == null
                    || EF.Functions.ILike(user.UserName, $"%{request.Name}%")
                    || EF.Functions.ILike(user.FirstName, $"%{request.Name}%")
                    || (user.LastName != null && EF.Functions.ILike(user.LastName, $"%{request.Name}%"))
                    || (user.Email != null && EF.Functions.ILike(user.Email, $"%{request.Name}%"))
                    || (user.PhoneNumber != null && EF.Functions.ILike(user.PhoneNumber, $"%{request.Name}%")))
            )
            .GroupBy(u => 1)
            .Select(g => new UserStatisticsGetDto
            {
                Count = g.Count(),
                AssignedCashCount = g.Count(u => u.CashAccountId != null),
                AssignedWorkerCount = g.Count(u => u.Worker != null),
                ActiveCount = g.Count(u => u.StatusId == 1),
                AssignedActiveCashCount = g.Count(u => u.CashAccountId != null && u.StatusId == 1),
                AssignedActiveWorkerCount = g.Count(u => u.StatusId == 1 && u.Worker != null),
                NotActiveCount = g.Count(u => u.StatusId == 2),
                AssignedNotActiveCashCount = g.Count(u => u.CashAccountId != null && u.StatusId == 2),
                AssignedNotActiveWorkerCount = g.Count(u => u.StatusId == 2 && u.Worker != null),
                Roles = new List<UserStatisticsByRoleGetDto>()
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? new UserStatisticsGetDto();

        var allRolesStats = await (
            from role in dbContext.UserRoles
            join user in dbContext.Users
                .Include(u => u.Worker)
                .Where(user => (request.UserId == null || user.Id == request.UserId)
                    && (request.RoleId == null || user.RoleId == request.RoleId)
                    && (request.BranchId == null || user.BranchId == request.BranchId)
                    && (request.StatusId == null || user.StatusId == request.StatusId)
                    && (request.CashAccountId == null || user.CashAccountId == request.CashAccountId)
                    && (request.Name == null
                        || EF.Functions.ILike(user.UserName, $"%{request.Name}%")
                        || EF.Functions.ILike(user.FirstName, $"%{request.Name}%")
                        || (user.LastName != null && EF.Functions.ILike(user.LastName, $"%{request.Name}%"))
                        || (user.Email != null && EF.Functions.ILike(user.Email, $"%{request.Name}%"))
                        || (user.PhoneNumber != null && EF.Functions.ILike(user.PhoneNumber, $"%{request.Name}%")))
                )
                on role.Id equals user.RoleId into userGroup
            from user in userGroup.DefaultIfEmpty()
            group user by new { role.Id, role.Name } into g
            select new UserStatisticsByRoleGetDto
            {
                RoleId = g.Key.Id,
                RoleName = g.Key.Name,
                UserCount = g.Count(u => u != null),
                AssignedCashCount = g.Count(u => u != null && u.CashAccountId != null),
                AssignedWorkerCount = g.Count(u => u != null && u.Worker != null),
                ActiveUsersCount = g.Count(u => u != null && u.StatusId == 1),
                AssignedActiveCashCount = g.Count(u => u != null && u.CashAccountId != null && u.StatusId == 1),
                AssignedActiveWorkerCount = g.Count(u => u != null && u.StatusId == 1 && u.Worker != null),
                NotActiveUserCount = g.Count(u => u != null && u.StatusId == 2),
                AssignedNotActiveCashCount = g.Count(u => u != null && u.CashAccountId != null && u.StatusId == 2),
                AssignedNotActiveWorkerCount = g.Count(u => u != null && u.StatusId == 2 && u.Worker != null)
            }
        ).ToListAsync(cancellationToken);

        statsData.Roles = allRolesStats.OrderBy(entity => entity.RoleId);

        return statsData;
    }
}
