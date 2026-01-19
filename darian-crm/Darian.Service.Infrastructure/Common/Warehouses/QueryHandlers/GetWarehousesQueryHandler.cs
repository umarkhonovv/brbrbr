using Darian.Service.Application.Common.Warehouses.Queries;
using Darian.Service.Application.Common.Warehouses.Services;
using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Queries;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Warehouses.QueryHandlers;

public class GetWarehousesQueryHandler(IWarehousesService warehousesService) : IQueryHandler<GetWarehousesQuery, List<WarehouseGetDto>>
{
    public async Task<List<WarehouseGetDto>> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = warehousesService.Get(entity => entity.IsCanceled == false);

        if (!string.IsNullOrEmpty(request.Name))
            query = query.Where(x => x.Name.ToLower().Contains(request.Name.ToLower()));

        if (request.BranchId is not null)
            query = query.Where(x => x.BranchId == request.BranchId);

        var orderByDescending = query.OrderByDescending(x => x!.Id);

        return await orderByDescending.Select(warehouse => new WarehouseGetDto
        {
            Id = warehouse!.Id,
            Name = warehouse.Name,
            Code = warehouse.Code,
            BranchId = warehouse.BranchId,
            BranchName = warehouse.Branch != null ? warehouse.Branch.Name : null
        }).ToListAsync(cancellationToken);
    }
}