using AutoMapper;
using Darian.Service.Application.Common.InventoryTransfers.Queries;
using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.InventoryTransfers.QueryHandlers;

public class GetInventoryTransferQueryHandler(ApplicationDbContext dbContext, IMapper mapper) : IQueryHandler<GetInventoryTransferQuery, List<InventoryTransferGetDto>>
{
    public async Task<List<InventoryTransferGetDto>> Handle(GetInventoryTransferQuery request, CancellationToken cancellationToken)
    {
        var transfers = dbContext.InventoryTransfers
            .Include(entity => entity.Lines)
            .ThenInclude(entity => entity.Item)
            .ThenInclude(entity => entity.Group)
            .Include(entity => entity.Lines)
            .ThenInclude(entity => entity.Item)
            .ThenInclude(entity => entity.Brand)
            .Include(entity => entity.Assets)
            .Include(entity => entity.FromWarehouse)
            .Include(entity => entity.ToWarehouse)
            .Include(entity => entity.FromBinLocation)
            .Include(entity => entity.ToBinLocation)
            .Include(entity => entity.FromBinLocationCell)
            .Include(entity => entity.ToBinLocationCell)
            .Include(entity => entity.Status)
            .Include(x => x.Worker)
            .Include(x => x.Receiver)
            .Include(x => x.ClientRequest)
            .Where(entity => true);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.Status))
            transfers = transfers.Where(entity => entity.Status.Name == request.FilterModel.Status);

        if (request.FilterModel.RequestId is not null)
            transfers = transfers.Where(entity => entity.ClientRequestId == request.FilterModel.RequestId);

        if (request.FilterModel.WorkerId is not null)
            transfers = transfers.Where(entity => entity.WorkerId == request.FilterModel.WorkerId);

        if (request.FilterModel.ReceiverId is not null) 
            transfers = transfers.Where(entity => entity.ReceiverId == request.FilterModel.ReceiverId);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.FromWarehouseName))
            transfers = transfers.Where(entity => entity.FromWarehouse.Name == request.FilterModel.FromWarehouseName);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ToWarehouseName))
            transfers = transfers.Where(entity => entity.ToWarehouse.Name == request.FilterModel.ToWarehouseName);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.FromBinLocationName))
            transfers = transfers.Where(entity => entity.FromBinLocation != null
                && entity.FromBinLocation.Name == request.FilterModel.FromBinLocationName);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ToBinLocationName))
            transfers = transfers.Where(entity => entity.ToBinLocation != null
                && entity.ToBinLocation.Name == request.FilterModel.ToBinLocationName);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.FromBinLocationCellName))
            transfers = transfers.Where(entity => entity.FromBinLocationCell != null
                && entity.FromBinLocationCell.Name == request.FilterModel.FromBinLocationCellName);

        if (!string.IsNullOrWhiteSpace(request.FilterModel.ToBinLocationCellName))
            transfers = transfers.Where(entity => entity.ToBinLocationCell != null
                && entity.ToBinLocationCell.Name == request.FilterModel.ToBinLocationCellName);

        var result = await transfers
                .OrderByDescending(x => x.Id)
                .Skip(request.FilterModel.Skip)
                .Take(request.FilterModel.PageSize)
                .ToListAsync(cancellationToken);

        return mapper.Map<List<InventoryTransferGetDto>>(result);
    }
}