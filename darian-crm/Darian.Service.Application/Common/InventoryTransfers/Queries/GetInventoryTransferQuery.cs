using Darian.Service.Application.DTOs.InventoryTransfers;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.InventoryTransfers.Queries;

public class GetInventoryTransferQuery(InventoryTransfersFilterModel  filterModel) : IQuery<List<InventoryTransferGetDto>>
{
    public InventoryTransfersFilterModel FilterModel { get; set; } = filterModel;
}