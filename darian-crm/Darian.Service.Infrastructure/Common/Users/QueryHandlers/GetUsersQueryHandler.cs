using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.Common.Users.Queries;
using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Users.QueryHandlers;

public class GetUsersQueryHandler(IUserService userService) : IQueryHandler<GetUsersQuery, List<UserGetDto>>
{
    public async Task<List<UserGetDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var query = userService.Get(/* entity => entity.IsCanceled == false */);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Name))
            query = query.Where(u =>
                u!.FirstName.ToLower().Contains(request.FilterModel.Name.ToLower()) ||
                u.LastName!.ToLower().Contains(request.FilterModel.Name.ToLower()));

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Contacts))
            query = query.Where(u => u!.Email!.Contains(request.FilterModel.Contacts, StringComparison.CurrentCultureIgnoreCase)
                                     || u.PhoneNumber!.Contains(request.FilterModel.Contacts, StringComparison.CurrentCultureIgnoreCase));

        if (request.FilterModel.RoleId != 0)
            query = query.Where(u => u!.RoleId == request.FilterModel.RoleId);

        if (request.FilterModel.BranchId != 0)
            query = query.Where(u => u!.BranchId == request.FilterModel.BranchId);

        if (request.FilterModel.StatusId != 0)
            query = query.Where(u => u!.StatusId == request.FilterModel.StatusId);

        if (request.FilterModel.LastLogin.HasValue)
            query = query.Where(u => u!.LastLogin == request.FilterModel.LastLogin);

        if (request.FilterModel.IsCanceled is not null)
            query = query.Where(entity => entity!.IsCanceled == request.FilterModel.IsCanceled);

        query = query.OrderByDescending(u => u!.Id)
                    .Skip(request.FilterModel.PageSize * request.FilterModel.Skip)
                    .Take(request.FilterModel.PageSize);
        
        return await query.Select(x => new UserGetDto
        {
            Id = x!.Id,
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
            PhoneNumber = x.PhoneNumber,
            RoleId = x.RoleId,
            RoleName = x.Role.Name,
            BranchId = x.BranchId,
            BranchName = x.Branch != null ? x.Branch.Name : string.Empty,
            UserName = x.UserName,
            Password = x.Password,
            StatusId = x.StatusId,
            Status = x.Status.Name,
            LastLogin = x.LastLogin ?? default,
            CreatedAt = x.CreatedTime,
            CashAccountId = x.CashAccountId,
            CashAccountBalance = x.CashAccount.Balance,
            CashAccountName = x.CashAccount.AccountName,
            WorkerId = x.Worker.Id,
            WorkerFullName = x.Worker.Name,
            //IsActive = x.IsActive,
        }).ToListAsync(cancellationToken);
    }
}