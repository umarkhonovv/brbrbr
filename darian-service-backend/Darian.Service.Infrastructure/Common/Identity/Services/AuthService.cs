using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.Common.Notifications;
using Darian.Service.Application.Models;
using Darian.Service.Domain.Identity;
using Darian.Service.Infrastructure.Common.Exceptions;
using SignInDetails = Darian.Service.Domain.Identity.SignInDetails;
using User = Darian.Service.Domain.Entities.Users.User;

namespace Darian.Service.Infrastructure.Common.Identity.Services;

public class AuthService(
    IUserService userService,
    IIdentitySecurityTokenService identitySecurityTokenService,
    IIdentitySecurityTokenGeneratorService identitySecurityTokenGeneratorService,
    IUserDeviceService userDeviceService,
    INotificationService notificationService) : IAuthService
{
    public async ValueTask<Tokens?> SignInByCodeAsync(
        SignInDetails signInDetails,
        CancellationToken cancellationToken = default
    )
    {
        var employee = await userService.SignInByCode(signInDetails, cancellationToken);


        if (employee is null)
            throw new CustomException(404, "Login yoki parol xato");

        if (employee.StatusId == 2)
            throw new CustomException(403, "Ushbu user hozirda aktiv emas.");

        var tokens = await CreateTokens(employee, cancellationToken);

        var token = new Tokens
        {
            FirstName = employee.FirstName,
            LastName = employee.LastName!,
            EmployeeId = employee.Id,
            Role = employee.Role.Name,
            WorkerId = employee.Worker?.Id,
            BranchId =  employee.BranchId ?? null,
            BranchName = employee.BranchId != null ? employee.Branch!.Name : null,
            AccessToken = tokens.AccessToken.Token,
            RefreshToken = tokens.RefreshToken.Token
        };
        
        employee.LastLogin = DateTime.UtcNow.AddHours(5);
        await userService.UpdateAsync(employee, cancellationToken);
            
        
        var userDevice =  userDeviceService.GetUserDevices(x => x.DeviceId == signInDetails.DeviceId).FirstOrDefault();

        if (userDevice is null)
        {
            userDevice = new UserDevice
            {
                EmployeeId = employee.Id,
                DeviceId = signInDetails.DeviceId ?? string.Empty,
                JobTitle = employee.Role.Name,
                Token = string.Empty,
                SalesPersonCode = -1
            };
            
            await userDeviceService.CreateAsync(userDevice, cancellationToken);
        }

        if (userDevice.EmployeeId != employee.Id || userDevice.JobTitle != employee.Role.Name)
        {
            userDevice.EmployeeId = employee.Id;
            userDevice.JobTitle = employee.Role.Name;

            await userDeviceService.UpdateAsync(userDevice,cancellationToken);
        }

        
        /*// Send notification to user
        await notificationService.SendNotificationAsync("Kirish",
            $"{employee.FirstName} {employee.LastName} tizimga kirish amalga oshirildi.",
            employee.Id, cancellationToken);*/
        
        return token;   
    }

    public async ValueTask<User?> GetByEmployeeId(int employeeId, CancellationToken cancellationToken)
    {
        return await userService.GetById(employeeId, cancellationToken);
    }


    private async Task<(Domain.Identity.AccessToken AccessToken, Domain.Identity.RefreshToken RefreshToken)> CreateTokens(User user,
        CancellationToken cancellationToken = default)
    {
        var accessToken = identitySecurityTokenGeneratorService.GenerateAccessToken(user);

        var refreshToken = identitySecurityTokenGeneratorService.GenerateRefreshToken(user);

        return (
            await identitySecurityTokenService.CreateAccessTokenAsync(accessToken,
                cancellationToken: cancellationToken),
            await identitySecurityTokenService.CreateRefreshTokenAsync(refreshToken,
                cancellationToken: cancellationToken));
    }
}