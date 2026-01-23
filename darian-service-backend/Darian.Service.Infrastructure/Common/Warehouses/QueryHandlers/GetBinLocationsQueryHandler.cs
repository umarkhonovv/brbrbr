using Darian.Service.Application.Common.Warehouses.Queries;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.QueryHandlers;

public class GetBinLocationsQueryHandler(IBinLocationsService binLocationsService)
    : IQueryHandler<GetBinLocationsQuery, List<BinLocationGetDto>>
{
    public async Task<List<BinLocationGetDto>> Handle(GetBinLocationsQuery request, CancellationToken cancellationToken)
    {
        var query = binLocationsService.Get(c => c.WarehouseId == request.WarehouseId);

        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(c => c.Name.ToLower().Contains(request.Name.ToLower()));

        return await query.OrderByDescending(x => x!.Id)
            .Select(binLocation => new BinLocationGetDto
            {
                Id = binLocation!.Id,
                Name = binLocation.Name,
                Code = binLocation.Code,
                WarehouseId = binLocation.WarehouseId,
                WarehouseName = binLocation.WarehouseId != null
                    ? binLocation.Warehouse!.Name
                    : null
            })
            .ToListAsync(cancellationToken);
    }
}