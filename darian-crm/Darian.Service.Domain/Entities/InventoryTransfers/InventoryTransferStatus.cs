using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.InventoryTransfers;

public class InventoryTransferStatus : Entity
{
    public string Name { get; set; } = default!;
    
    public string NameUz { get; set; } = default!;
    
    public string NameRu { get; set; } = default!;
    
    public ICollection<InventoryTransfer> InventoryTransfers { get; set; } = new List<InventoryTransfer>();
}