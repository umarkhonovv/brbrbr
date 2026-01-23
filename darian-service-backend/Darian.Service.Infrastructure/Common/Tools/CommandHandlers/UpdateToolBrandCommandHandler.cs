using Darian.Service.Application.Common.Tools.Commands;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tools.CommandHandlers;

public class UpdateToolBrandCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateToolBrandCommand, ToolBrandGetDto>
{
    public async Task<ToolBrandGetDto> Handle(UpdateToolBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = await dbContext.Set<ToolBrand>().FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id, cancellationToken)
            ?? throw new ArgumentException($"Brand with id {request.Dto.Id} does not exist.");
        brand.Name = request.Dto.Name;
        await dbContext.SaveChangesAsync(cancellationToken);

        return new() { Id = brand.Id, Name = brand.Name };
    }
}