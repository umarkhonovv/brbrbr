using Darian.Service.Application.Common.Regions.Queries;
using Darian.Service.Application.Common.Regions.Service;
using Darian.Service.Application.DTOs.Areas;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Commons.Regions.QueryHandlers;

public class GetVillagesQueryHandler(IRegionsService regionsService) : IQueryHandler<GetVillagesQuery, List<VillagesGetDto>>
{
    public Task<List<VillagesGetDto>> Handle(GetVillagesQuery request, CancellationToken cancellationToken)
    {
        var query = regionsService.GetVillages(x => x.DistrictId == request.DistrictId);

        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(c => c.NameUz.ToLower().Contains(request.Name.ToLower()) ||
                                     c.NameRu!.ToLower().Contains(request.Name.ToLower()) ||
                                     c.NameOz!.ToLower().Contains(request.Name.ToLower()));


        return query.Select(village => new VillagesGetDto
        {
            Id = village.Id,
            NameUz = village.NameUz,
            NameRu = village.NameRu,
            NameOz = village.NameOz,
            SoatoId = village.SoatoId,
            DistrictId = village.DistrictId
        }).ToListAsync(cancellationToken);
    }
}