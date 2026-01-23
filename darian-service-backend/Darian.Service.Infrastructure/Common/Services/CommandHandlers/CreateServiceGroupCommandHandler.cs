using AutoMapper;
using Darian.Service.Application.Common.Services.Commands;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Services.CommandHandlers;

internal class CreateServiceGroupCommandHandler(
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : ICommandHandler<CreateServiceGroupCommand, CommonDto>
{
    public async Task<CommonDto> Handle(CreateServiceGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await dbContext.ServiceGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(entity => entity.Name == request.Name);

        if (group is not null)
            throw new InvalidOperationException($"Service with NAME '{group.Name}' is already exists with ID '{group.Id}'.");

        group = new () { Name = request.Name };

        await dbContext.AddAsync(group, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<CommonDto>(group);
    }
}
