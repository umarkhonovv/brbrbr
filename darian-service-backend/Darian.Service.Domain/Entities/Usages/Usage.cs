using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Warehouses;

namespace Darian.Service.Domain.Entities.Usages;

public class Usage : AuditableEntity
{
    public DateOnly DocDate { get; set; }
    
    public int? ClientRequestId { get; set; }
    
    public int? CreatedByUserId { get; set; }
    
    public ClientRequest? ClientRequest { get; set; }
    
    public List<UsageItem> UsageItems { get; set; } = [];
}