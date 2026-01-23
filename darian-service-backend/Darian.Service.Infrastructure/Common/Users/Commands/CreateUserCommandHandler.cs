using AutoMapper;
using Darian.Service.Application.Common.CashAccounts.Services;
using Darian.Service.Application.Common.Commons.Branches.Services;
using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.Common.Users;
using Darian.Service.Application.Common.Users.Commands;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Infrastructure.Common.Users.Commands;

public class CreateUserCommandHandler(
    IUserService userService,
    IBranchesService branchesService,
    IUserRolesService userRolesService,
    IUserStatusService userStatusService,
    IWorkersService workersService,
    ICashAccountService cashAccountService,
    IMapper mapper) : ICommandHandler<CreateUserCommand, User>
{
    public async Task<User> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var userCreateDto = request.UserCreateDto;

        var branch = (Branch?)default;
        if (userCreateDto.BranchId is not null)
        {
            branch = await branchesService.GetByIdAsync(userCreateDto.BranchId.Value, cancellationToken)
                ?? throw new ArgumentException($"Branch with ID {userCreateDto.BranchId} does not exist.");
        }

        var userRole = await userRolesService.GetByIdAsync(userCreateDto.RoleId, cancellationToken);
        if (userRole == null)
            throw new ArgumentException($"User role with ID {userCreateDto.RoleId} does not exist.");

        var userStatus = await userStatusService.GetByIdAsync(userCreateDto.StatusId, cancellationToken);
        if (userStatus == null)
            throw new ArgumentException($"User status with ID {userCreateDto.StatusId} does not exist.");

        var user = mapper.Map<User>(userCreateDto);

        if (userCreateDto.WorkerId is not null)
        {
            var worker = await workersService.GetByIdAsync((int)userCreateDto.WorkerId, cancellationToken);
            if (worker == null)
                throw new ArgumentException($"Worker with ID {userCreateDto.WorkerId} does not exist.");
            user.Worker = worker;

            user.CreatedTime = DateTime.UtcNow.AddHours(5);

            if (userCreateDto.CashAccountId is not null)
            {
                var cashAccount = await cashAccountService.GetByIdAsync(userCreateDto.CashAccountId.Value, cancellationToken)
                    ?? throw new ArgumentException($"Cash account with ID '{userCreateDto.CashAccountId.Value}' is not exist.");
                user.CashAccount = cashAccount;
                worker.CashAccount = cashAccount;
            }

            var createdUserWorker = await userService.CreateAsync(user, cancellationToken);

            if (createdUserWorker == null)
                throw new InvalidOperationException("Failed to create user with worker.");

            // Update worker's user reference
            worker.User = createdUserWorker;
            await workersService.UpdateAsync(worker, cancellationToken);

            return createdUserWorker;
        }


        user.CreatedTime = DateTime.UtcNow.AddHours(5);
        user.Worker = null; // Ensure Worker is null if not provided

        if (userCreateDto.CashAccountId is not null)
        {
            var cashAccount = await cashAccountService.GetByIdAsync(userCreateDto.CashAccountId.Value, cancellationToken)
                ?? throw new ArgumentException($"Cash account with ID '{userCreateDto.CashAccountId.Value}' is not exist.");
            user.CashAccount = cashAccount;
        }

        var createdUser = await userService.CreateAsync(user, cancellationToken);

        if (createdUser == null)
            throw new InvalidOperationException("Failed to create user.");

        return createdUser;
    }
}