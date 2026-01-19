using Darian.Service.Application.DTOs.Item;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Items.Queries;

public class GetItemWarehousesQuery(ItemWarehouseFilterModel filterModel) : IQuery<List<ItemWarehouseGetDto>>
{
    public ItemWarehouseFilterModel FilterModel { get; set; } = filterModel;
}