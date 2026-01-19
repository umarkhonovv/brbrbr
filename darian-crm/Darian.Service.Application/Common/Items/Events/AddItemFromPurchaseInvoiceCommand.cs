using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Purchases;

namespace Darian.Service.Application.Common.Items.Events;

public class AddItemFromPurchaseInvoiceCommand(PurchaseDocument purchaseDocument) : ICommand<bool>
{
    public PurchaseDocument PurchaseDocument { get; set; } = purchaseDocument;
}