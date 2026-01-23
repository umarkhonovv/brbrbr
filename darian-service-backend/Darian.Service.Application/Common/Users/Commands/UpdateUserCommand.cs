using Darian.Service.Application.DTOs.Users;
using Darian.Service.Domain.Common.Commands;
using Telegram.Bot.Types;

namespace Darian.Service.Application.Common.Users.Commands;

public class UpdateUserCommand(UserUpdateDto userUpdateDto) : ICommand<bool>
{
    public UserUpdateDto UserUpdateDto { get; set; } = userUpdateDto;
}