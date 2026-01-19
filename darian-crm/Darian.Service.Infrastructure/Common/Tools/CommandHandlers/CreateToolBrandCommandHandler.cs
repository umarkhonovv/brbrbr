using Darian.Service.Application.Common.Tools.Commands;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;

namespace Darian.Service.Infrastructure.Common.Tools.CommandHandlers;

public class CreateToolBrandCommandHandler(
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateToolBrandCommand, ToolBrandGetDto>
{
    public async Task<ToolBrandGetDto> Handle(CreateToolBrandCommand request, CancellationToken cancellationToken)
    {
        var brand = (await dbContext.AddAsync(new ToolBrand { Name = request.Dto.Name })).Entity;
        await dbContext.SaveChangesAsync(cancellationToken);

        return new () { Id = brand.Id, Name = brand.Name };
    }
}