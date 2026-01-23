using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Cars;
using Darian.Service.Domain.Entities.CashAccounts;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Writeoffs;

namespace Darian.Service.Domain.Entities.Workers;

public class Worker : AuditableEntity
{
    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public int GroupId { get; set; }
    public WorkerGroup Group { get; set; } = null!;


    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;

    public int? UserId { get; set; }
    public User? User { get; set; } = default!;

    public string? Region { get; set; }
    public string? Status { get; set; }
    public int? CashAccountId { get; set; }
    public CashAccount? CashAccount { get; set; }

    public ICollection<CashExpenseLine> CashExpenseLines { get; set; } = [];

    public ICollection<WriteOff> WriteOffs { get; set; } = [];

    public ICollection<ClientRequest> Requests { get; set; } = [];
    
    public ICollection<InventoryTransfer> InventoryTransfers { get; set; } = [];

    public ICollection<Car> Cars { get; set; } = [];
}