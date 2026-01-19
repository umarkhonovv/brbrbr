using AutoMapper;
using Darian.Service.Application.Common.WriteOffs.Commands;
using Darian.Service.Application.Common.WriteOffs.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Infrastructure.Common.WriteOffs.CommandHandlers;

public class CreateWriteOffReasonCommandHandler(IWriteOffReasonsService writeOffReasonsService, IMapper mapper) : ICommandHandler<CreateWriteOffReasonCommand, bool>
{
    public async Task<bool> Handle(CreateWriteOffReasonCommand request, CancellationToken cancellationToken)
    { 
        var writeOffReason = mapper.Map<WriteOffReason>(request.WriteOffReasonCreateDto);

        return await writeOffReasonsService.CreateAsync(writeOffReason, cancellationToken) is not null;
    }
}