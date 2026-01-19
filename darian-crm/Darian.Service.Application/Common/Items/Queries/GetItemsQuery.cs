using Darian.Service.Application.DTOs.Item;
using Darian.Service.Application.Filter;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Items.Queries;

public class GetItemsQuery(ItemsFilterModel filterModel) : IQuery<List<ItemsGetDto>>
{
    public ItemsFilterModel FilterModel { get; set; } = filterModel;
}