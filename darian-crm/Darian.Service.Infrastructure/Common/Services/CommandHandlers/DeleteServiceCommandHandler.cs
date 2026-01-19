using Darian.Service.Application.Common.Services.Commands;
using Darian.Service.Application.Common.Services.Service;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Persistence.DataContexts;

namespace Darian.Service.Infrastructure.Common.Services.CommandHandlers;

public class DeleteServiceCommandHandler(ApplicationDbContext dbContext, IServicesService servicesService) : ICommandHandler<DeleteServiceCommand, bool>
{
    public async Task<bool> Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var clientRequest = dbContext.Set<ClientRequest>()
            .Any(entity => entity.ServiceId == request.Id);
        if (clientRequest)
            throw new InvalidOperationException("A service is exists in client request.");

        var result = await servicesService.DeleteByIdAsync(request.Id, cancellationToken);
    
        return result is not null ? true : false;
    }
}