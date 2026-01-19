using AutoMapper;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.Common.Users;
using Darian.Service.Application.Common.Users.Commands;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Identity;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Darian.Service.Infrastructure.Common.Users.Commands;

public class UpdateUserCommandHandler(
    IUserService userService,
    IBranchesService branchesService,
    IUserRolesService userRolesService,
    IWorkersService workersService,
    IUserStatusService userStatusService,
    IUserContext userContext,
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateUserCommand, bool>
{
    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userService.GetById(request.UserUpdateDto.Id, cancellationToken);
        if (user == null)
            throw new KeyNotFoundException($"User with ID {request.UserUpdateDto.Id} not found.");


        var branch = (Branch?)default;
        if (request.UserUpdateDto.BranchId is not null)
        {
            branch = await branchesService.GetByIdAsync(request.UserUpdateDto.BranchId.Value, cancellationToken)
                ?? throw new ArgumentException($"Branch with ID {request.UserUpdateDto.BranchId} does not exist.");
        }

        var userRole = await userRolesService.GetByIdAsync(request.UserUpdateDto.RoleId, cancellationToken);
        if (userRole == null)
            throw new ArgumentException($"User role with ID {request.UserUpdateDto.RoleId} does not exist.");

        var userStatus = await userStatusService.GetByIdAsync(request.UserUpdateDto.StatusId, cancellationToken);
        if (userStatus == null)
            throw new ArgumentException($"User status with ID {request.UserUpdateDto.StatusId} does not exist.");

        var workerCash = await workersService.Get(entity => entity.UserId == user.Id).FirstOrDefaultAsync(cancellationToken);
        if (workerCash != null)
            workerCash.CashAccountId = null;

        if (request.UserUpdateDto.WorkerId is not null)
        {
            var worker = await workersService.GetByIdAsync(request.UserUpdateDto.WorkerId.Value, cancellationToken);
            if (worker == null)
                throw new ArgumentException($"Worker with ID {request.UserUpdateDto.WorkerId} does not exist.");

            user.Worker = worker;
        }
        else
        {
            user.Worker = null;
        }

        var log = new AuditLog
        {
            EntityId = user.Id,
            EntityType = nameof(User),
            ModifiedById = userContext.GetRequiredUserId(),
            ModifiedTime = DateTimeOffset.UtcNow,
            OldValueJson = await GetChangesAsync(user.Id, cancellationToken)
        };

        user.UserName = request.UserUpdateDto.UserName;
        user.FirstName = request.UserUpdateDto.FirstName;
        user.LastName = request.UserUpdateDto.LastName;
        user.Email = request.UserUpdateDto.Email;
        user.PhoneNumber = request.UserUpdateDto.PhoneNumber;
        user.RoleId = request.UserUpdateDto.RoleId;
        user.StatusId = request.UserUpdateDto.StatusId;
        user.BranchId = request.UserUpdateDto.BranchId;
        user.Password = request.UserUpdateDto.Password;
        user.ModifiedTime = DateTime.UtcNow.AddHours(5);
        user.CashAccountId = request.UserUpdateDto.CashAccountId;
        //user.IsActive = request.UserUpdateDto.IsActive;
        if (user.Worker is not null)
            user.Worker.CashAccountId = user.CashAccountId;

        var updatedUser = await userService.UpdateAsync(user, cancellationToken);

        if (updatedUser == null)
            throw new InvalidOperationException("Failed to update user.");

        log.NewValueJson = await GetChangesAsync(user.Id);
        await dbContext.AddAsync(log);
        await dbContext.SaveChangesAsync();

        return true;
    }

    public async Task<string> GetChangesAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext
            .Set<User>()
            .AsNoTracking()
            .Select(x => new UserGetDto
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
                CreatedAt = x.CreatedTime
            })
            .FirstOrDefaultAsync(entity => entity.Id == id);

        var option = new JsonSerializerOptions
        {
            WriteIndented = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
        };

        return JsonSerializer.Serialize(entity, option);
    }
}