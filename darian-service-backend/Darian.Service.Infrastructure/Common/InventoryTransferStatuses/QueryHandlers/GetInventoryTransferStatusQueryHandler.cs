using AutoMapper;
using Darian.Service.Application.Common.InventoryTransferStatuses.Queries;
using Darian.Service.Application.Common.InventoryTransferStatuses.Services;
using Darian.Service.Application.DTOs;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.InventoryTransferStatuses.QueryHandlers;

public class GetInventoryTransferStatusQueryHandler(IInventoryTransferStatusService service, IMapper mapper) : IQueryHandler<GetInventoryTransferStatusQuery, List<CommonDto>>
{
    public async Task<List<CommonDto>> Handle(GetInventoryTransferStatusQuery request, CancellationToken cancellationToken)
    {
        var data = await service
            .Get(null)
            .Skip(request.FilterModel.Skip)
            .Take(request.FilterModel.PageSize)
            .ToListAsync(cancellationToken);

        return mapper.Map<List<CommonDto>>(data);
    }
}