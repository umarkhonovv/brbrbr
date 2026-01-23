using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Assets;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Workers;

namespace Darian.Service.Domain.Entities.InventoryTransfers;

public class InventoryTransfer : AuditableEntity
{
    public DateOnly DocDate { get; set; }

    public int FromWarehouseId { get; set; }
    public Warehouse FromWarehouse { get; set; } = default!;
    public int? FromBinLocationId { get; set; }
    public BinLocation? FromBinLocation { get; set; }
    public int? FromBinLocationCellId { get; set; }
    public BinLocationCell? FromBinLocationCell { get; set; }

    public int ToWarehouseId { get; set; }
    public Warehouse ToWarehouse { get; set; } = default!;
    public int? ToBinLocationId { get; set; }
    public BinLocation? ToBinLocation { get; set; }
    public int? ToBinLocationCellId { get; set; }
    public BinLocationCell? ToBinLocationCell { get; set; }

    public int StatusId { get; set; }
    public InventoryTransferStatus Status { get; set; } = default!;

    public string? Description { get; set; }
    
    public int? WorkerId { get; set; }
    
    public Worker? Worker { get; set; }

    public int? ReceiverId { get; set; } 
    public Worker? Receiver { get; set; }

    public string? Warranty { get; set; }

    public int? ClientRequestId { get; set; }

    public ClientRequest? ClientRequest { get; set; } 
    
    public ICollection<InventoryTransferLine> Lines { get; set; } = [];

    public ICollection<Asset> Assets { get; set; } = [];
}