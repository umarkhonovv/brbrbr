using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Installments;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Domain.Entities.Purchases;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Usages;
using Darian.Service.Domain.Entities.Writeoffs;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.Items;

public class Item : AuditableEntity
{
    public string Code { get; set; } = null!;
    
    public EItemType ItemType { get; set; }
    
    public int? BrandId { get; set; }
    
    public ItemBrand? Brand { get; set; }
    
    public int? GroupId { get; set; }
    
    public ItemGroup? Group { get; set; }

    public int? UnitOfMeasureId { get; set; }
    public UnitOfMeasure? UnitOfMeasure { get; set; }
    
    public string? TypeOfGood { get; set; }
    
    public string? SerialNumber { get; set; }

    public string? BatchNumber { get; set; }
    
    public int? ItemModelId { get; set; }
    
    public ItemModel? ItemModel { get; set; }
    
    public string? Freon { get; set; }
    
    public string? Model { get; set; } = null!;
    
    public decimal? Price { get; set; }

    public decimal InstallmentPrice { get; set; }

    public ECurrency? Currency { get; set; }
    
    public decimal MinQuantity { get; set; } = 1;
    
    public List<UsageItem> UsageItems { get; set; } = [];

    public List<ItemAsset>? Assets { get; set; } = [];
    
    public List<ItemWarehouse> ItemWarehouses { get; set; } = [];
    
    public List<WriteOff> WriteOffs { get; set; } = [];
    
    public List<PurchaseDocumentLine> PurchaseDocumentLines { get; set; } = [];

    public List<Installment> Installments { get; set; } = [];
    
    // 🔥 New back navigation
    public List<ClientRequest> ClientRequests { get; set; } = [];
    
    public ICollection<InvoiceLines> InvoiceLines { get; set; } = new List<InvoiceLines>();

}   