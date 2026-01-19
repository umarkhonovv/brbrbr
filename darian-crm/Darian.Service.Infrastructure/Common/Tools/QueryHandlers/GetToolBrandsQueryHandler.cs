using AutoMapper;
using Darian.Service.Application.Common.Tools.Queries;
using Darian.Service.Application.DTOs.Tools;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Tools.QueryHandlers;

public class GetToolBrandsQueryHandler(
    IMapper mapper,
    ApplicationDbContext dbContext
    ) : IQueryHandler<GetToolBrandsQuery, List<ToolBrandGetDto>>
{
    public async Task<List<ToolBrandGetDto>> Handle(GetToolBrandsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Set<ToolBrand>().AsQueryable();

        if (request.Filter.Id is not null)
            query = query.Where(entity => entity.Id == request.Filter.Id);

        if (request.Filter.Name is not null)
            query = query.Where(entity => entity.Name.ToLower().Contains(request.Filter.Name.ToLower()));

        query = query
            .OrderByDescending(entity => entity.Id)
            .Skip(request.Filter.Skip)
            .Take(request.Filter.PageSize);

        var tools = await query.ToListAsync(cancellationToken);

        return mapper.Map<List<ToolBrandGetDto>>(tools);
    }
}
