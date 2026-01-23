using AutoMapper;
using Darian.Service.Application.Common.Services.Commands;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Services.CommandHandlers;

internal class UpdateServiceGroupCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateServiceGroupCommand, CommonDto>
{
    public async Task<CommonDto> Handle(UpdateServiceGroupCommand request, CancellationToken cancellationToken)
    {
        var existGroup = await dbContext.ServiceGroups
            .Where(entity => entity.Id == request.Id)
            .Select(entity => new
            {
                Group = entity,
                NameConflict = dbContext.ServiceGroups.Any(gr => gr.Name == request.Name && gr.Id != request.Id)
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new ArgumentNullException($"Service group is not found with ID '{request.Id}'.");


        if (existGroup.NameConflict)
            throw new InvalidOperationException($"Service with NAME '{request.Name}' already exists.");

        existGroup.Group.Name = request.Name;

        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<CommonDto>(existGroup.Group);
    }
}
