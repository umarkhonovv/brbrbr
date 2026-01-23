using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Domain.Entities.Items;

public class ItemWarehouse : Entity
{
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    
    public string? BatchNumber { get; set; }
    
    public int? BinLocationId { get; set; }
    public BinLocation? BinLocation { get; set; }
    
    public int? BinLocationCellId { get; set; }
    public BinLocationCell? BinLocationCell { get; set; }

    public decimal OnHand { get; set; }
    
    public decimal MinimumStock { get; set; }
    
    public int? PictureId { get; set; }
    
    public List<ItemWarehouseAsset>? Assets { get; set; } = [];
}