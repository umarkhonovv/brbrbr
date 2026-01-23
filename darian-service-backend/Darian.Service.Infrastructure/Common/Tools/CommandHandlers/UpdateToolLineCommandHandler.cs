using AutoMapper;
using Darian.Service.Application.Common.Tools.Commands;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tools.CommandHandlers;

public class UpdateToolLineCommandHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : ICommandHandler<UpdateToolLineCommand, ToolLineGetDto>
{
    public async Task<ToolLineGetDto> Handle(UpdateToolLineCommand request, CancellationToken cancellationToken)
    {
        var line = await dbContext.ToolLines.Include(entity => entity.Tool).FirstOrDefaultAsync(entity => entity.Id == request.Dto.Id)
            ?? throw new ArgumentNullException($"Tool line with id {request.Dto.Id} does not exist.");
        var worker = await dbContext.Workers.FirstOrDefaultAsync(entity => entity.Id == request.Dto.WorkerId, cancellationToken)
            ?? throw new ArgumentNullException($"Worker with id {request.Dto.WorkerId} does not exist.");

        if (line.Tool.OnHand < request.Dto.Quantity - line.Quantity)
            throw new ArgumentException("Quantity cannot exceed the available stock.");

        //line.Tool.OnHand = line.Tool.OnHand - request.Dto.Quantity + line.Quantity;
        line.Quantity = request.Dto.Quantity;
        line.WorkerId = request.Dto.WorkerId;
        line.Worker = worker;

        await dbContext.SaveChangesAsync(cancellationToken);

        return mapper.Map<ToolLineGetDto>(line);
    }
}