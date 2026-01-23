using Darian.Service.Application.Common.Warehouses.Queries;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.QueryHandlers;

public class GetBinLocationCellsQueryHandler(IBinLocationCellsService binLocationCellsService)
    : IQueryHandler<GetBinLocationCellsQuery, List<BinLocationCellsGetDto>>
{
    public async Task<List<BinLocationCellsGetDto>> Handle(GetBinLocationCellsQuery request, CancellationToken cancellationToken)
    {
        var query = binLocationCellsService.Get(x => x.BinLocationId == request.BinLocationId);

        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(c => c!.Name.ToLower().Contains(request.Name.ToLower()));

        return await query.OrderByDescending(x => x!.Id)
            .Select(x => new BinLocationCellsGetDto
            {
                Id = x!.Id,
                Name = x.Name,
                Code = x.Code,
                BinLocationId = x.BinLocationId,
                BinLocationName = x.BinLocationId != null
                    ? x.BinLocation!.Name
                    : null
            })
            .ToListAsync(cancellationToken);
    }
}