using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Domain.Entities.Installments;

public class Installment : AuditableEntity
{
    public int ItemId { get; set; }
    public Item Item { get; set; } = default!;

    public int ClientId { get; set; }
    public Client Client { get; set; } = default!;

    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public string? SerialNumber { get; set; }
    public string? Comment { get; set; }

    public DateOnly SalesDate { get; set; }
    public DateOnly InstallationDate { get; set; }
    public DateOnly WarrantyDate { get; set; }

    public ICollection<InstallmentAsset> Assets { get; set; } =[];
}