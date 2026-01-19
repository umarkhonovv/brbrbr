using Darian.Service.Application.DTOs;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;
using Darian.Service.Domain.Entities.InventoryTransfers;

namespace Darian.Service.Application.Common.InventoryTransferStatuses.Queries;

public class GetInventoryTransferStatusQuery(InventoryTransferStatusesFilterModel filterModel) : IQuery<List<CommonDto>>
{
    public InventoryTransferStatusesFilterModel FilterModel { get; set; } = filterModel;
}