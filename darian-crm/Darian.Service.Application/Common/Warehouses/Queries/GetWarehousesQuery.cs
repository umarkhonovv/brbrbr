using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Warehouses.Queries;

public class GetWarehousesQuery(string? name, int? branchId) : IQuery<List<WarehouseGetDto>>
{
    public string? Name { get; set; } = name;
    
    public int? BranchId { get; set; } = branchId;
}