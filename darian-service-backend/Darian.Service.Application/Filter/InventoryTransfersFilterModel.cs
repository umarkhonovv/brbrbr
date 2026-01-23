using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Application.Filter;

public class InventoryTransfersFilterModel : FilterPagination
{
    public string? Status { get; set; }

    public int? WorkerId { get; set; }
    public int? ReceiverId { get; set; }
    public int? RequestId { get; set; }

    public string? FromWarehouseName { get; set; }
    public string? ToWarehouseName { get; set; }

    public string? FromBinLocationName { get; set; }
    public string? ToBinLocationName { get; set; }

    public string? FromBinLocationCellName { get; set; }
    public string? ToBinLocationCellName { get; set; }
}