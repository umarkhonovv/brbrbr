using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.Purchases;

public class PurchaseDocumentLine : Entity
{
    public int PurchaseDocumentId { get; set; }
    
    public PurchaseDocument PurchaseDocument { get; set; } = null!;
    
    public int LineNum { get; set; }

    public int ItemId { get; set; }
    
    public Item Item { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    public string Currency { get; set; } = null!;

    public EDocObjectType BaseType { get; set; } = 0;
    
    public int? BaseId { get; set; } 
    
    public int? BaseLineId { get; set; }
    
    public int WarehouseId { get; set; }
    
    public decimal OpenQuantity { get; set; }
    
    public decimal LineTotal { get; set; }
    
    public EDocStatus LineStatus { get; set; } = EDocStatus.Open;

    public Warehouse Warehouse { get; set; } = null!;

    public int? BinLocationId { get; set; }

    public BinLocation? BinLocation { get; set; }

    public int? BinLocationCellId { get; set; }
    
    public BinLocationCell? BinLocationCell { get; set; }
}