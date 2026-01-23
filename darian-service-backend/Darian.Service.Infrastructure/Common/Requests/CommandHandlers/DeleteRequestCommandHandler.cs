using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

public class DeleteRequestCommandHandler(ApplicationDbContext dbContext, IRequestsService requestsService)
    : ICommandHandler<DeleteRequestCommand, bool>
{
    public async Task<bool> Handle(DeleteRequestCommand request, CancellationToken cancellationToken)
    {
        var deletedRequest = await requestsService.DeleteByIdAsync(request.Id, cancellationToken);

        return deletedRequest is not null ? true : false;
    }
}