using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Purchases;

namespace Darian.Service.Domain.Entities.Suppliers;

public class Supplier : Entity
{
    public string? Name { get; set; } = null!;

    public ICollection<PurchaseDocument> PurchaseDocuments { get; set; } = [];
}