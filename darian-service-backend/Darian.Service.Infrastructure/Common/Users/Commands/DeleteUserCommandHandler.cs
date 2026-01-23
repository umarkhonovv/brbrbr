using Darian.Service.Application.Common.Identity.Service;
using Darian.Service.Application.Common.Users.Commands;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;

namespace Darian.Service.Infrastructure.Common.Users.Commands;

public class DeleteUserCommandHandler(ApplicationDbContext dbContext, IUserService userService) : ICommandHandler<DeleteUserCommand, bool>
{
    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var result = await userService.DeleteByIdAsync(request.Id, cancellationToken);

        return request is not null ? true : false;
    }
}