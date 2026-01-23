using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Users.Commands;

public class DeleteUserCommand(int id) : ICommand<bool>
{
    public int Id { get; set; } = id;
}