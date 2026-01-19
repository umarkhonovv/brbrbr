using AutoMapper;
using Darian.Service.Application.Common.Specifications.Queries;
using Darian.Service.Application.DTOs.Specifications;
using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Infrastructure.Helpers;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Specifications.QueryHandlers;

public class GetSpecificationQueryHandler(IEntityRepositoryBase<Specification, ApplicationDbContext> repository,
    ApplicationDbContext dbContext,
    IMapper mapper
    ) : IQueryHandler<GetSpecificationQuery, List<SpecificationGetDto>>
{
    public async Task<List<SpecificationGetDto>> Handle(GetSpecificationQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get();

        if (request.FilterModel.ItemName is not null)
            query = query.Where(entity => entity.Item.Brand != null
                && entity.Item.Brand.Name.ToLower().Contains(request.FilterModel.ItemName.ToLower()));

        query = query
            .Include(entity => entity!.Item)
                .ThenInclude(x => x.Brand)
            .Include(entity => entity!.Item)
                .ThenInclude(x => x.Group)
            .Include(entity => entity!.Item)
            .ThenInclude(x => x.Brand)

            .Include(entity => entity.Lines)
                .ThenInclude(entity => entity.Item)
            .Include(entity => entity.Assets)
            .OrderByDescending(x => x.Id)
            .Skip(request.FilterModel.Skip)
            .Take(request.FilterModel.PageSize);

        var result = await query.ToListAsync(cancellationToken: cancellationToken);

        return mapper.Map<List<SpecificationGetDto>>(result);
    }
}