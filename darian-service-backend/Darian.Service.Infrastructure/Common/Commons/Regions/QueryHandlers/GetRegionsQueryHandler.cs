using Darian.Service.Application.Common.Regions.Queries;
using Darian.Service.Application.DTOs.Areas;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Persistence.DataContexts;
using Darian.Service.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Regions.QueryHandlers;

public class GetRegionsQueryHandler(IEntityRepositoryBase<Region, ApplicationDbContext> repository)
    : IQueryHandler<GetRegionsQuery, List<RegionsGetDto>>
{
    public Task<List<RegionsGetDto>> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
    {
        var query = repository.Get();

        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(c => c.NameUz.ToLower().Contains(request.Name.ToLower()) ||
                                     c.NameRu!.ToLower().Contains(request.Name.ToLower()) ||
                                     c.NameOz!.ToLower().Contains(request.Name.ToLower()));

        return query.Select(x => new RegionsGetDto
        {
            Id = x.Id,
            NameUz = x.NameUz,
            NameRu = x.NameRu,
            NameOz = x.NameOz,
            SoatoId = x.SoatoId,
            RegionCarNumber = x.RegionCarNumber

        }).ToListAsync(cancellationToken);
    }
}