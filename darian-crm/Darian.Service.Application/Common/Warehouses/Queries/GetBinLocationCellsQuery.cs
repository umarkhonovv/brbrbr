using Darian.Service.Application.DTOs.Warehouses;
using Darian.Service.Domain.Common.Queries;

namespace Darian.Service.Application.Common.Warehouses.Queries;

public class GetBinLocationCellsQuery(string? name, int binLocationId) : IQuery<List<BinLocationCellsGetDto>>
{
    public string? Name { get; set; } = name;
    
    public int BinLocationId { get; set; } = binLocationId;
}