using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Installments;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Writeoffs;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.Clients;

public class Client : AuditableEntity
{
    public string CardCode { get; set; } = null!;

    public string CardName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string? AccountPhone { get; set; }

    public ECardType CardType { get; set; }

    public int RegionId { get; set; }

    public Region Region { get; set; } = null!;

    public int DistrictId { get; set; }

    public District District { get; set; } = null!;

    public int? VillageId { get; set; }

    public Village? Village { get; set; }

    public string? PhoneNumber1 { get; set; }
    public string? PhoneNumber2 { get; set; }
    public string? PhoneNumber3 { get; set; }

    public string Address { get; set; } = null!;

    public string? TelegramId { get; set; }

    public int GroupId { get; set; }

    public ClientGroup Group { get; set; } = null!;

    public ICollection<ClientRequest> Requests { get; set; } = new List<ClientRequest>();
    
    public ICollection<ClientRequestDraft> ClientRequestDrafts { get; set; } = [];
    
    //WriteOffs
    public ICollection<WriteOff> WriteOffs { get; set; } = new List<WriteOff>();

    public ICollection<Installment> Installments { get; set; } = [];
    
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

}