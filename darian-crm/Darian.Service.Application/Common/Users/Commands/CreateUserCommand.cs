using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Application.Common.Users.Commands;

public class CreateUserCommand(UserCreateDto userCreateDto) : ICommand<User>
{
    public UserCreateDto UserCreateDto { get; set; } = userCreateDto;
}