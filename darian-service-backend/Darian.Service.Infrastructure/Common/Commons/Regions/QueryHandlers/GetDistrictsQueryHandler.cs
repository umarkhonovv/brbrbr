using Darian.Service.Application.Common.Regions.Queries;
using Darian.Service.Application.Common.Regions.Service;
using Darian.Service.Application.DTOs.Areas;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Regions.QueryHandlers;

public class GetDistrictsQueryHandler(IRegionsService regionsService) : IQueryHandler<GetDistrictsQuery, List<DistrictsGetDto>>
{
    public Task<List<DistrictsGetDto>> Handle(GetDistrictsQuery request, CancellationToken cancellationToken)
    {
        var query = regionsService.GetDistricts(x => x.RegionId == request.RegionId);

        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(c => c.NameUz.ToLower().Contains(request.Name.ToLower()) ||
                                     c.NameRu!.ToLower().Contains(request.Name.ToLower()) ||
                                     c.NameOz!.ToLower().Contains(request.Name.ToLower()));

        return query.Select(district => new DistrictsGetDto
        {
            Id = district.Id,
            NameUz = district.NameUz,
            NameRu = district.NameRu,
            NameOz = district.NameOz,
            SoatoId = district.SoatoId,
            RegionId = district.RegionId
        }).ToListAsync(cancellationToken);
    }
}