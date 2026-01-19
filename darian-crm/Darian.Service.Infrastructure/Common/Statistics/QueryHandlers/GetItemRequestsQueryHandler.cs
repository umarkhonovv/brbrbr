//using Darian.Service.Application.Common.Clients.Queries;
//using Darian.Service.Application.DTOs.Statistics;
//using Darian.Service.Domain.Common.Queries;
//using Darian.Service.Persistence.DataContexts;
//using Microsoft.EntityFrameworkCore;

//namespace Darian.Service.Infrastructure.Common.Statistics.QueryHandlers;

//public class GetItemRequestsQueryHandler(ApplicationDbContext applicationDbContext) : IQueryHandler<GetItemRequestsQuery, List<RequestItemsStats>>
//{
//    public async Task<List<RequestItemsStats>> Handle(GetItemRequestsQuery request, CancellationToken cancellationToken)
//    {
//        // Get all possible statuses first
//        var allStatuses = await applicationDbContext.ClientRequestStatuses.ToListAsync(cancellationToken: cancellationToken);

//        var clientRequests = await applicationDbContext.ClientRequests
//            .Include(cr => cr.RequestStatus)
//            .Where(cr => !string.IsNullOrEmpty(cr.Brand) && !string.IsNullOrEmpty(cr.Model))
//            .ToListAsync(cancellationToken: cancellationToken);

//        var items = await applicationDbContext.Items
//            .Include(i => i.Brand)
//            .Include(i => i.Group)
//            .Where(i => i.ItemModel != null)
//            .ToListAsync(cancellationToken: cancellationToken);

//        var joinedData = from cr in clientRequests
//                         join i in items
//                             on new { cr.Brand, cr.Model }
//                             equals new { Brand = i.Brand?.Name, ItemModelName = i.ItemModel?.Name } into itemJoin
//                         from item in itemJoin.DefaultIfEmpty()
//                         select new
//                         {
//                             Brand = cr.Brand ?? item?.Brand?.Name,
//                             Group = item?.Group?.Name,
//                             Model = cr.Model ?? item.ItemModel.Name,
//                             Status = cr.RequestStatus.Name,
//                             RequestId = cr.Id
//                         };

//        var result = joinedData
//            .GroupBy(x => new { x.Brand, x.Group, x.Model })
//            .Select(g => new RequestItemsStats
//            {
//                Brand = g.Key.Brand,
//                Group = g.Key.Group,
//                Model = g.Key.Model,
//                RequestsQuantity = g.Count(),
//                StatusLines = allStatuses.Select(status => new RequestItemsStatLines
//                {
//                    Status = status.Name,
//                    Quantity = g.Count(x => x.Status == status.Name)
//                })
//            })
//            .OrderByDescending(x => x.RequestsQuantity)
//            .ToList();

//        return result;
//    }
//}