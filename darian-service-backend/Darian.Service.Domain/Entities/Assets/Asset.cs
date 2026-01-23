using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Expenses;
using Darian.Service.Domain.Entities.InventoryTransfers;

namespace Darian.Service.Domain.Entities.Assets;

public class Asset : Entity
{
    public string? Title { get; set; }

    public string Key { get; set; } = null!;

    public string Path { get; set; } = null!;

    public string? Extension { get; set; }
    
    public bool IsRequired { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ExpenseId { get; set; }

    public Expense? Expense { get; set; }

    public int? InventoryTransferId { get; set; }

    public InventoryTransfer? InventoryTransfer {  get; set; }
}
