using Darian.Service.Application.Common.Usages.Queries;
using Darian.Service.Application.DTOs.Usages;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Persistence.DataContexts;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Infrastructure.Common.Usages.QueryHandler;

public class GetUsagesQueryHandler(ApplicationDbContext applicationDbContext) : IQueryHandler<GetUsagesQuery, List<UsagesGetDto>>
{
    public async Task<List<UsagesGetDto>> Handle(GetUsagesQuery request, CancellationToken cancellationToken)
    {
        var query = applicationDbContext.Usages
            .Include(x => x.UsageItems)
            .ThenInclude(x => x.Item)
            .Include(x => x.UsageItems)
            .ThenInclude(x => x.Warehouse)
            .Include(x => x.ClientRequest)
            .AsQueryable();

        if (request.FilterModel.RequestId is not null)
            query = query.Where(x => x.ClientRequestId == request.FilterModel.RequestId);

        //oder by created time desc and paination
        query = query.OrderByDescending(x => x.CreatedTime)
            .Skip((request.FilterModel.Skip) * request.FilterModel.PageSize)
            .Take(request.FilterModel.PageSize);


        var usages = await query.Select(x => new UsagesGetDto
        {
            ClientRequestId = x.ClientRequestId,
            CreatedByUserId = x.CreatedByUserId,
            DocDate = x.DocDate,
            Id = x.Id,
            UsageItems = x.UsageItems.Select(ui => new UsageItemGetDto()
            {
                ItemId = ui.ItemId,
                ItemGroup = ui.Item.Group != null ? ui.Item.Group.Name : string.Empty,
                ItemBrand = ui.Item.Brand != null ? ui.Item.Brand!.Name : string.Empty,
                ItemModel = ui.Item.ItemModel != null ? ui.Item.ItemModel.Name : string.Empty,
                Quantity = ui.Quantity,
                WarehouseId = ui.WarehouseId,
                WarehouseName = ui.Warehouse.Name
            }).ToList()
        }).ToListAsync(cancellationToken: cancellationToken);


        return usages;
    }
}