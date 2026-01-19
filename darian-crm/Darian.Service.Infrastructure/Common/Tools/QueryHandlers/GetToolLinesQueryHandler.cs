using AutoMapper;
using Darian.Service.Application.Common.Tools.Queries;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tools.QueryHandlers;

public class GetToolLinesQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetToolLinesQuery, List<ToolLineGetDto>>
{
    public async Task<List<ToolLineGetDto>> Handle(GetToolLinesQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Set<ToolLine>().AsQueryable();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.ToolId is not null)
            query = query.Where(entity => entity.ToolId == request.Filter.ToolId);

        if (request.Filter.WorkerId is not null)
            query = query.Where(entity => entity.WorkerId == request.Filter.WorkerId);

        if (request.Filter.MinQuantity is not null)
            query = query.Where(entity => entity.Quantity >= request.Filter.MinQuantity);

        if (request.Filter.MaxQuantity is not null)
            query = query.Where(entity => entity.Quantity <= request.Filter.MaxQuantity);

        query = query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize)
            .Include(entity => entity.Worker)
            .Include(entity => entity.Tool);

        var tools = await query.ToListAsync(cancellationToken);

        return mapper.Map<List<ToolLineGetDto>>(tools);
    }
}