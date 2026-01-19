using AutoMapper;
using Darian.Service.Application.Common.Tools.Queries;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tools.QueryHandlers;

public class GetToolsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetToolsQuery, List<ToolGetDto>>
{
    public async Task<List<ToolGetDto>> Handle(GetToolsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Set<Tool>().AsQueryable();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.BrandId is not null)
            query = query.Where(entity => entity.BrandId == request.Filter.BrandId);

        if (request.Filter.Name is not null)
            query = query.Where(entity => entity.Name.ToLower().Contains(request.Filter.Name.ToLower()));

        if (request.Filter.MinPrice is not null)
            query = query.Where(entity => entity.Price >= request.Filter.MinPrice);

        if (request.Filter.MaxPrice is not null)
            query = query.Where(entity => entity.Price <= request.Filter.MaxPrice);

        if (request.Filter.MinOnHand is not null)
            query = query.Where(entity => entity.Price >= request.Filter.MinOnHand);

        if (request.Filter.MaxOnHand is not null)
            query = query.Where(entity => entity.Price <= request.Filter.MaxOnHand);

        query = query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize)
            .Include(entity => entity.Assets)
            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Worker)
            .Include(entity => entity.Brand);

        var tools = await query.ToListAsync(cancellationToken);

        return mapper.Map<List<ToolGetDto>>(tools);
    }
}
