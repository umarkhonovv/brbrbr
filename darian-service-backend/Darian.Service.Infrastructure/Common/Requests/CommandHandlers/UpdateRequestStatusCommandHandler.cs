using Darian.Service.Application.Common.Requests.Commands;
using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Infrastructure.Common.Requests.CommandHandlers;

public class UpdateRequestStatusCommandHandler(IRequestsService requestsService) : ICommandHandler<UpdateRequestStatusCommand, bool>
{
    public async Task<bool> Handle(UpdateRequestStatusCommand request, CancellationToken cancellationToken)
    {
        return await requestsService.UpdateStatusAsync(request.UpdateRequestStatusDto, cancellationToken);
    }
}