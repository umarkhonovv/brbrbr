using AutoMapper;
using Darian.Service.Application.Common.Tools.Commands;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tools.CommandHandlers;

public class CreateToolLineCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<CreateToolLineCommand, ToolLineGetDto>
{
    public async Task<ToolLineGetDto> Handle(CreateToolLineCommand request, CancellationToken cancellationToken)
    {
        var line = mapper.Map<ToolLine>(request.Dto);

        var tool = await dbContext.Tools.FirstOrDefaultAsync(entity => entity.Id == request.Dto.ToolId, cancellationToken)
            ?? throw new ArgumentNullException($"Brand with id {request.Dto.ToolId} does not exist.");
        var worker = await dbContext.Workers.FirstOrDefaultAsync(entity => entity.Id == request.Dto.WorkerId, cancellationToken)
            ?? throw new ArgumentNullException($"Worker with id {request.Dto.ToolId} does not exist.");

        if (request.Dto.Quantity > tool.OnHand)
            throw new InvalidOperationException("Quantity cannot exceed the available stock.");
        //tool.OnHand -= line.Quantity;
        line.Tool = tool;
        line.Worker = worker;

        await dbContext.AddAsync(line, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<ToolLineGetDto>(line);
    }
}