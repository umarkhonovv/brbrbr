using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Warehouses.Queries;

public class GetBinLocationsQuery(string? name, int warehouseId) : IQuery<List<BinLocationGetDto>>
{
    public string? Name { get; set; } = name;
 
    public int WarehouseId { get; set; } = warehouseId;
}